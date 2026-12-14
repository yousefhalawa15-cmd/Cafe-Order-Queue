# Cafe Order Queue

## Project Description
A simple C# console application that manages cafe orders using a Queue data structure.

## Features
- Add new customer orders.
- Reject orders with blank customer names or items.
- Serve the oldest waiting order.
- Display all waiting orders.
- Show the total number of waiting orders.
- Handle empty queues.

## How to Run
1. Open the project in Visual Studio 2022.
2. Open the `cafe_sreves.sln` file.
3. Run the program using Ctrl + F5.

## Data Structure
The program uses a Queue that follows FIFO (First In, First Out).

The first order added is the first order served.

## Empty Queue
If there are no waiting orders, the program displays a message saying that no orders are waiting.
