#!/usr/bin/env bash

# ==============================================================================
# Lesson 13: Reading From stdin ('read')
# Purpose: Capture interactive user input (or piped data) from standard input
# into variables at runtime.
# C# mental model: similar to Console.ReadLine(), except it assigns directly
# into a variable name rather than returning a string.
#
# SYNTAX:
#   read [-options] [variable...]
#
# COMMON OPTIONS:
#   -r  - Raw input: disables backslash escaping (recommended by default)
#   -p  - Prompt: prints a message without a trailing newline before reading
#   -s  - Silent: hides typed characters (used for passwords/secrets)
#   -t  - Timeout: fails after N seconds if no input is provided
#
# DEFAULTS & GOTCHAS:
#   - If no variable name is given, Bash stores the line in $REPLY.
#   - When multiple variables are given, input is split on whitespace (IFS)
#     and the last variable receives the remaining text on the line.
#   - With '-s', Bash does NOT echo the Enter key, so add 'echo ""' afterward
#     to move the cursor to a new line.
# ==============================================================================

# 1. Basic read
echo "What is your name?"
read -r name
echo "Hello, $name!"

echo ""

# 2. Read with an inline prompt (-p)
read -rp "name: " name
echo "Hello, $name!"

echo ""

# 3. Read securely / silently (-s combined with -p)
read -rsp "password: " password
echo ""                                 # Moves output to the next line after -s
echo "Password captured (length: ${#password})"

# ------------------------------------------------------------------------------
# Simulated Execution Example:
#
# abdullah@fedora:~$ ./"13- read-from-stdin.sh"
# What is your name?
# Abdullah
# Hello, Abdullah!
#
# name: Fahad
# Hello, Fahad!
#
# password:
# Password captured (length: 8)
# abdullah@fedora:~$
# ------------------------------------------------------------------------------