#!/usr/bin/env bash

# ==============================================================================
# Lesson 17: Conditional Expressions (if / elif / else / fi)
# Purpose: Branch execution based on whether a command/expression succeeds
# (exit code 0 = true) or fails (non-zero = false).
# C# mental model: similar to if / else if / else, except Bash checks exit
# codes rather than booleans, and closes the block with 'fi' ('if' backwards).
#
# SYNTAX NOTES:
#   - ';' before 'then' is required when 'then' is on the same line as 'if'.
#   - Prefer [[ ... ]] in Bash (keyword: safer quoting, supports && / || inside).
#     Use [ ... ] only for strict POSIX 'sh' portability (spaces inside [ ] are mandatory).
#   - Use '=' for string equality inside [ ... ] ('==' is a Bash extension for [[ ... ]]).
# ==============================================================================

# 1. Basic if / fi (matching the POSIX [ ... ] demo)
if [ "foo" = "foo" ]; then
    echo "expression evaluated as true"
fi

echo ""



# 2. Full if / elif / else / fi using Bash [[ ... ]]
status="running"

if [[ "$status" == "running" ]]; then
    echo "Service is active"
elif [[ "$status" == "stopped" ]]; then
    echo "Service is stopped"
else
    echo "Unknown status: $status"
fi

echo ""



# 3. Nested if statements (each 'if' needs its own matching 'fi')
read -rp "Enter a number: " i

if ! [[ "$i" =~ ^-?[0-9]+$ ]]; then
    echo "Error: Not an integer"
    exit 1  # exit with an error to indicate validation failed, and deal with it as needed
else
    if (( i % 2 == 0 )); then
        echo "$i is even"
    else
        echo "$i is odd"
    fi
fi