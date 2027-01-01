#!/usr/bin/env bash

# command is a command that works like the which command, 
# but is a bash built-in and exists on all distros and more comprehensive 
# recognizes executables in $PATH, shell built-ins, functions, and aliases
# and most importantly return a reliable exit code

# the & is just standard output and error in one symbol (1> and 2>)
# those stds are treated and defined as devices, and in our case we want to send any output to a black hole
# cuz we only care about exit code, dont want to show outputs to user , the black hole happens to be /dev/null


distro_id=$(source /etc/os-release && echo "$ID")
if [[ $distro_id == "fedora" ]] ; then
  pm="dnf"
else
  pm="apt"
fi 

# ----------------- initial check ups

function check_docker()
{
  echo "Checking Docker..."
  
  if ! command -v docker &> /dev/null; then
    
    echo "Docker is not installed, installing..."
    if ! command -v curl &> /dev/null; then
      echo "curl is not installed, installing..."
      sudo $pm install curl -y # -y to approve without asking
    fi
    
    curl -fsSL https://get.docker.com -o get-docker.sh 
    sudo sh get-docker.sh
    rm -f get-docker.sh
  else
    echo "Docker is installed"
  fi 
  
  # 2- docker process check:
  # old distros dont have systemd 
  if ! systemctl is-active --quiet docker; then
    echo "Enabling Docker service..."
    sudo systemctl enable --now docker # --now will start it
  else
    echo "Docker service is enabled and running"
  fi
  
  return 0
}


# 3- sql-server container check
function check_sqlserver()
{
  echo "Checking SQL-Server..."
  # ----------------------- container check
  # we check and close any active sql server containers
  # we get active sqlserver container id (the -q), by filtering based on ancestor name (image of the container)
  container_id=$(sudo docker container ls --filter "ancestor=mcr.microsoft.com/mssql/server:2022-latest" -q) 
  
  # -z checks the variable length, which will tell us if there is a container running
  # 0 means no value, which means true 
  if ! [[ -z $container_id ]]; then   
    echo "Existing running sql server container and being deleted.."
    sudo docker rm -f "$container_id" &> /dev/null  || return 1 # rm will delete only stopped ones, but adding -f (force) to delete regardless
  fi 
  
  # pull and install image and container
  sudo docker run --rm --name mssql-db -h mssql-db -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=P@ssw0rd" -d mcr.microsoft.com/mssql/server:2022-latest && echo "SQL Server container started"
  
  
  # ----------------------- engine connection check
  # we make sure that sql server engine has started inside container is started and running
  # it takes a bit of time to initialize after creating the container so we use a loop for multiple attempts
  max_attempts=9
  connected=false
 
  for ((attempt=1; attempt<=max_attempts; attempt++)); do
    if sudo docker exec mssql-db /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'P@ssw0rd' -C -Q "SELECT 1" &> /dev/null; then
      echo "Connected to SQL Server engine successfully."
      connected=true
      break
    fi
 
    echo "Attempt $attempt/$max_attempts: SQL Server not ready yet, retrying in 5s..."
    sleep 5
  done
 
  if [[ "$connected" == false ]]; then
    echo "Failed to connect to SQL Server after $max_attempts attempts." >&2 # echo's std out will be std err of my script process
    return 1
  fi
  
  
  # ----------------------- database and tables creation
  # will be 100% running at this point
  # we execute the query inside the container, creating db and table
  sudo docker exec mssql-db /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'P@ssw0rd' -C -Q \
  "create database namesDB;"
  
  sudo docker exec mssql-db /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'P@ssw0rd' -C -Q \
  "use namesDB; create table passwd
  (id int primary key identity(1,1), name varchar(50), uid int, gid int, comments varchar(255), home_dir varchar(255), default_shell varchar(40))"
  
  return 0
}


function run_checks()
{
  echo "Running checks..."
  if ! check_docker; then 
      return 1
  fi
  echo "Docker setup complete and ready"
    
  if ! check_sqlserver; then 
    return 1
  fi
  echo "SQL Server setup complete and ready"
  
  return 0
}




function execute_passwd_etl()
{
  echo "Executing.."
  # Generate all INSERT statements in the loop and pipe them into a single sqlcmd call.
  # -i on docker exec is required so Docker forwards stdin into sqlcmd inside the container.
  {
    while IFS=: read -r name _ uid gid comment home_dir default_shell; do
      printf "INSERT INTO passwd (name, uid, gid, comments, home_dir, default_shell) VALUES ('%s', %d, %d, '%s', '%s', '%s');\n" \
        "$name" "$uid" "$gid" "$comment" "$home_dir" "$default_shell"
    done < /etc/passwd
  } | sudo docker exec -i mssql-db /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -P 'P@ssw0rd' -C -d namesDB || return 1

  echo "All passwd rows inserted."
  return 0
}



# shellcheck disable=SC2317
function execute_passwd_etl_BAD()
{
  # Redirect /etc/passwd into the loop's stdin and read it one line at a time.
  # IFS=: splits each line strictly on colons (not spaces), keeping empty fields aligned.
  # -r prevents read from treating backslashes as escape characters.
  # _ is a throwaway variable for field 2 (the 'x' password placeholder).
  
  
  # right now this is so bad
  # cuz im executing and spawning processes once per line in passwd which is 57 in my case !!
  # we can loop here to prepare statements then pass to the sqlcmd one timme
  row=1
  while IFS=: read -r name _ uid gid comment home_dir default_shell; do
    # every variable here belongs to the exact same row
    sudo docker exec mssql-db /opt/mssql-tools18/bin/sqlcmd \
      -S localhost -U sa -P 'P@ssw0rd' -C -d namesDB -Q \
      "insert into passwd (name, uid, gid, comments, home_dir, default_shell)
       values ('$name', $uid, $gid, '$comment', '$home_dir', '$default_shell');" || return 1
       
      echo "Row $row inserted to table"
      ((row++))
      
  done < /etc/passwd
  
  return 0
}



main()
{
  if ! run_checks; then 
    exit 1
  fi
  if ! execute_passwd_etl; then 
    exit 1
  fi
  
  exit 0
}

main "$@"
