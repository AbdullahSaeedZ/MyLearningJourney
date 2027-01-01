#!/usr/bin/env bash

# ==============================================================================
# Lesson 19: Combining Functions, Conditionals, and Regex Validation
# Purpose: Wrap a check inside a reusable function that returns an exit code
# (0 = true, 1 = false) so it can be used directly inside an 'if' statement.
# C# mental model: similar to writing a helper method like IsInt() and calling
# it in an if condition—except Bash inspects the function's exit code.
# ==============================================================================

read -p "enter a number: " num

function is_int()
{
    if [[ "$num" =~ ^-?[0-9]+$ ]]; then
        return 0
    else
        return 1
    fi
}

# 'if' calls is_int and branches on its exit code (0 = true, 1 = false)
if is_int; then
    echo "$num is an integer"
else
    echo "$num is not an integer"
fi