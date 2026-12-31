#!/usr/bin/env bash

# ==============================================================================
# Lesson 6: Indexed and Associative Arrays
# Elements are separated by WHITESPACE (spaces, tabs, newlines) — not commas.
# ==============================================================================

# 1. Indexed arrays (-a)  0-indexed, dynamic size, sparse indexes allowed
declare -a names=(abdullah fahad)      # -a is optional with (...) syntax
names[2]="new item"                    # Quote values that contain spaces
names+=("saeed")                       # Append to the end

# $names alone ONLY prints index 0, not the whole array
echo "First element (\$names): $names"
echo "Index 0: ${names[0]}"
echo "Index 2: ${names[2]}"
echo "All elements: ${names[@]}"
echo "Element count: ${#names[@]}"
echo "All indexes: ${!names[@]}"

echo ""



# 2. Associative arrays (-A) — C# Dictionary<string, string> equivalent
# -A is MANDATORY (without it, string keys evaluate to 0 and overwrite index 0).
# Requires Bash 4.0+. Iteration order is NOT guaranteed.
declare -A user=(
    [name]="abdullah"
    [city]="Dammam"
    [track]="backend"
)

user[course]="bash"                    # Add or overwrite a key-value pair

echo "Name: ${user[name]}"
echo "Course: ${user[course]}"
echo "All values: ${user[@]}"
echo "All keys: ${!user[@]}"           # Note the '!' prefix for keys
echo "Entry count: ${#user[@]}"