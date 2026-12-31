#!/usr/bin/env bash

# ==============================================================================
# Lesson 11: Positional Parameters (CLI Arguments)
# Purpose: Used when passing arguments to a script/command so your script can
# control, validate, or inspect (query) those values at runtime.
# C# mental model: like 'string[] args' in Main(string[] args), except $0 is
# the script name/path itself (so user arguments start at $1).
#
# SPECIAL PARAMETERS:
#   $0  - Name/path of the script
#   $#  - Number of command-line arguments passed (excludes $0)
#   $*  - List of all command-line arguments (single string when quoted: "$*")
#   $@  - Same as $*, but keeps arguments as separate elements when quoted ("$@")
#   $1  - 1st positional parameter
#   $2  - 2nd positional parameter (use braces for 10+: ${10}, ${11}, ...)
# ==============================================================================

echo "Script name: $0"
echo "The total number of arguments is: $#"
echo "All arguments (\$*): $*"
echo "All arguments (\$@): $@"
echo "The first arg is: $1"
echo "The second arg is: $2"

# ------------------------------------------------------------------------------
# Simulated Execution Example:

# abdullah@fedora:~$ ./11-positional-parameters.sh abdullah 123 hello
# Script name: ./11-positional-parameters.sh
# The total number of arguments is: 3
# All arguments ($*): abdullah 123 hello
# All arguments ($@): abdullah 123 hello
# The first arg is: abdullah
# The second arg is: 123

# ------------------------------------------------------------------------------