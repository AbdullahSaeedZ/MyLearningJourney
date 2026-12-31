#!/usr/bin/env bash

# ==============================================================================
# Lesson 15: While Loops
# Purpose: Keep executing commands AS LONG AS a test command returns exit code 0
# (true / success). Stops the moment the condition returns non-zero (false).
# C# mental model: identical to while (condition) { ... }, except the condition
# is a command's exit code rather than a boolean expression.
#
# Syntax:
#   while <test-command>
#   do
#       <commands...>
#   done
# ==============================================================================

i=0
while [[ $i -le 10 ]]
do
    echo "$i"
    ((i++))
done