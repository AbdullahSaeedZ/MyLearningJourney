#!/usr/bin/env bash

# ==============================================================================
# Lesson 20: While Loop with Functions & Case Conversion
# Purpose: Keep prompting the user in a loop and validating input with a
# function until they type a sentinel word ("stop", case-insensitive).
#
# PARAMETER EXPANSION (Bash 4.0+):
#   ${var,,}  - Converts all characters to lowercase (like C# .ToLower())
#   ${var^^}  - Converts all characters to uppercase (like C# .ToUpper())
#
# Behavior note: Because the 'while' condition is checked at the START of each
# iteration, typing "stop" still runs the 'if/else' block once and prints
# "stop is not an integer" before exiting the loop on the next check.
# ==============================================================================

function is_int()
{
    if [[ "$num" =~ ^-?[0-9]+$ ]]; then
        return 0
    else
        return 1
    fi
}

# ${num} allows us to perform operations on the variable:
# ${num,,} -> lowercase
# ${num^^} -> uppercase
while [[ "${num,,}" = "stop" ]]
do
    read -p "enter a number: " num

    if is_int; then
        echo "$num is an integer"
    else
        echo "$num is not an integer"
    fi
done

