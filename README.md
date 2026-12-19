# Rock Paper Scissors

A one-player web game built with ASP.NET Core.

## About

Rock Paper Scissors is a web application where a player competes against the computer.

The game supports a customizable number of moves. Players can add, delete, rename, and reorder moves through the settings page.

## Features

- Play against the computer without registration or authentication.
- Customize game moves.
- Support any odd number of moves (3 or more).
- Drag and drop to change the order of moves.
- Determine the winner automatically.
- Fair Play verification using HMAC-SHA256.
- Display the HMAC commitment and secret key after each round.

## Technologies

- C#
- ASP.NET Core
- JavaScript
- HTML and CSS
- Bootstrap
- HMAC-SHA256

## How to Run

1. Clone the repository:

   `git clone https://github.com/baysangur095/TASK_4.git`

2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Run the application.

## Fair Play

The computer generates its move and a secret key before the player makes a choice.

It calculates an HMAC-SHA256 commitment and shows it to the player.

After the player chooses a move, the computer reveals its move and secret key. The player can independently verify the commitment.

## Author

Developed as part of the Itransition Intern .NET Developer course.