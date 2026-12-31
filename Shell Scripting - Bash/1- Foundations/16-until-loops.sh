#!/usr/bin/env bash

# ==============================================================================
# Lesson 16: Until Loops
# Purpose: The exact opposite of 'while'—keeps executing AS LONG AS the test
# command returns non-zero (false). Stops the moment it returns exit code 0
# (true / success).
# C# mental model: equivalent to while (!condition) { ... }.
#
# Syntax:
#   until <test-command>
#   do
#       <commands...>
#   done
# ==============================================================================

i=0
until [[ $i -eq 10 ]]
do
    echo "$i"
    ((i++))
done