# Day 1 — Introduction
JavaScript is a dynamically typed programming language. Browsers use it for interaction; Node.js runs it outside browsers. HTML defines structure, CSS presentation, and JavaScript behavior. ASP.NET Core can supply backend APIs.

## Practice
Open index.html and press F12 to inspect the console, or run node script.js.

## Assignment
Calculate profit for 20 shares bought at 1200 and sold at 1350. Formula: (sell - buy) * quantity. Expected: 3000 before fees.

## Interview questions
1. What is JavaScript? A dynamically typed programming language.
2. Can it run outside browsers? Yes, using runtimes such as Node.js.
3. What is console.log? A method to output debugging information.

## Solution
```js
const profit = (1350 - 1200) * 20;
console.log(profit);
```
