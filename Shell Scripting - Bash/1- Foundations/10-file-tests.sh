#!/usr/bin/env bash

# Lesson 10: File Test Operators
# Used to answer questions about files and directories before running commands:
#   - Does this file exist?
#   - Is it a regular file or a directory?
#   - Can the current user read, write, or execute it?
#   - Is it empty or does it contain data?
# Return convention: 0 = true (condition holds), 1 = false.
# Works with both [[ ... ]] (preferred in Bash) and 'test' / [ ... ] (POSIX).

target="/etc/hosts"

# Common checks
[[ -e "$target" ]]; echo "Exists (-e):           $?"   # File, dir, or symlink
[[ -f "$target" ]]; echo "Regular file (-f):     $?"   # Exists & is a regular file
[[ -d "$target" ]]; echo "Directory (-d):        $?"   # Exists & is a directory
[[ -r "$target" ]]; echo "Readable (-r):         $?"   # Current user can read
[[ -w "$target" ]]; echo "Writable (-w):         $?"   # Current user can write
[[ -x "$target" ]]; echo "Executable (-x):       $?"   # Current user can execute
[[ -s "$target" ]]; echo "Non-empty (-s):        $?"   # Size > 0 bytes

echo ""

# POSIX 'test' equivalents
test -f "$target"; echo "test -f $target: $?"          # 0 (true)
test -r "$target"; echo "test -r $target: $?"          # 0 (true)

# Guard-clause pattern: run command only if file exists
[[ -f "$target" ]] && echo "Safe to read $target"