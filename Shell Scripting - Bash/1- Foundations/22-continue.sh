#!/usr/bin/env bash

# ==============================================================================
# Lesson 22: Loop Control — continue
# Purpose: Skip the rest of the current iteration and jump straight to the
# next iteration of the loop.
# C# mental model: identical to 'continue;' inside a for/while/foreach loop.
#
# SYNTAX:
#   continue [n]   - Skips to the next iteration of the 'n'-th enclosing loop
#                    (default n = 1).
# ==============================================================================

# 1. Skip even numbers in a for loop
for ((i=1; i<=5; i++))
do
    if (( i % 2 == 0 )); then
        continue
    fi
    echo "Odd: $i"
done

echo ""
