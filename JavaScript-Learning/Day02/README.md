# Day 2 — var, let and const

Use const by default, let when reassignment is needed, and understand var for legacy code. var is function-scoped (or global at classic script top level); let and const are block-scoped. var declarations are initialized to undefined before execution; let and const are inaccessible in their temporal dead zone. const prevents reassignment, not object mutation.

```js
const symbol = "TCS";
let price = 3500;
price = 3550;
const stock = { symbol, price };
stock.price = 3600;
console.log(stock);
```

## Exercise
Declare a constant quantity of 10 and a mutable price of 100. Update price to 120 and calculate total value.

## Solution
```js
const quantity = 10;
let price = 100;
price = 120;
console.log(quantity * price); // 1200
```

## Interview questions
- Difference between let and const? Both block-scoped; only let permits reassignment.
- Can const objects be mutated? Yes, unless separately protected.
- What is TDZ? The period before lexical binding initialization when access throws ReferenceError.
