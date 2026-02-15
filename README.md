# TST-Cipher

A C# console application that lets the user encrypt text using an implementation of a combined
Transposition-Substitution-Transposition cipher.

## Overview

The project explores combined cipher implementation.

- **Subject**: Cryptography
- **Semester**: 5
- **Year**: 2022

## Features

- Encrypt text using a combined Transposition-Substitution-Transposition cipher
  - Encryption - `Plain text -> Columnar transposition -> Direct substitution -> Columnar transposition -> Cryptogram`
  - Decryption - `Cryptogram -> Columnar transposition -> Direct substitution -> Columnar transposition -> Plain text`
  - Columnar transposition - The message is written out in rows of a fixed length, and then read out again column by
    column, and the columns are chosen in some scrambled order. Both the width of the rows and the permutation of the
    columns are usually defined by a keyword. For example, the keyword ZEBRAS is of length 6 (so the rows are of
    length
    6), and the permutation is defined by the alphabetical order of the letters in the keyword. In this case, the
    order
    would be "6 3 2 4 1 5".
  - Direct substitution - Each character of the plain text is substituted with a specified number (Randomly generated
    2-digit number in this case)
  - The user specifies the keywords used for the Columnar transposition (Works best when keyword length is a divisor of the
    plain text length!).
- See intermediate cryptograms
- Supported characters - `[A-Z], [a-z], ' ', ',', ';', ':', '!', '?', '-', '.'`

## Screenshots

### Enter keys

![Enter keys](docs/images/enter-keys.png)

### Result

![Result](docs/images/result.png)

## Tech Stack

- C#

## Running locally

- Open project in Visual Studio and press Start

OR

1. Go to Releases and download `BubbleSort Visualiser.exe`
2. Run `BubbleSort Visualiser.exe`