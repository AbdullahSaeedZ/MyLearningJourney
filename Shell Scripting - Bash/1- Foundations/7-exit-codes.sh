#!/usr/bin/env bash

# ==============================================================================
# Lesson 7: Exit Codes ($?)
# No try/catch exceptions in Bash. Every command returns an integer (0-255).
#   0     = Success (true)   <-- Opposite of C# booleans!
#   1-255 = Failure (false)
#
# DEFAULT BEHAVIOR ON ERROR:
#   In C#, an unhandled error throws an exception and stops the method immediately.
#   In Bash, a failed command (non-zero exit code) does NOT stop the script.
#   Bash prints the error (if any) and blindly keeps executing the next line.
#
# OPTING INTO FAIL-FAST ('set -e'):
#   Adding 'set -e' tells Bash to abort the script as soon as a simple command
#   returns a non-zero exit code  —  closer to C#'s unhandled exception behavior.
#   (Caveat: it does not abort inside 'if' conditions, '&&'/'||', or pipelines
#   unless paired with 'set -o pipefail'.)
# ==============================================================================

# 1. Successful command (exit code 0)
ls /tmp > /dev/null
echo "ls /tmp exit code: $?"           # 0



# 2. Failed command (non-zero exit code)
ls /does-not-exist 2> /dev/null
echo "Failed ls exit code: $?"         # 2 (path not found)

# Gotcha: $? is overwritten after EVERY command, including echo itself
echo "Previous echo exit code: $?"     # 0



# 3. Capturing an exit code before anything overwrites it
ls /does-not-exist 2> /dev/null
status=$?
echo "Captured status: $status"



# 4. Default behavior demo: script KEEPS RUNNING after a failure
echo "Before failing command"
ls /does-not-exist 2> /dev/null        # Returns 2 (fails), script does NOT stop
echo "After failing command (this STILL runs by default!)"



# 5. Uncomment the 3 lines below to see 'set -e' stop the script immediately:
# set -e
# ls /does-not-exist 2> /dev/null      # Fails -> script ABORTS right here
# echo "This line will NEVER run with set -e"



# 6. Explicit script exit code (without 'exit', returns last command's code)
# 'exit' terminates the CURRENT shell session/process immediately:
#   - All variables and state created in that session are discarded when it ends.
#   - The specified code (0-255) is returned to the parent process.
#   - In a normal script run (./script.sh), it only closes the script's child
#     shell—not your main terminal. Run directly inside a terminal or persistent
#     session, it closes/resets that session itself.
exit 0