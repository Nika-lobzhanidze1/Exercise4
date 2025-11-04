// Part 1
let a: number = 5;
let b: string = "5";
let c: number = 5.0;

console.log("a + c =", a + c);
console.log("b + String(c) =", b + String(c));
console.log("Number(b) + a =", Number(b) + a);
console.log("String(a) + b =", String(a) + b);
console.log("a + Number(c) =", a + Number(c));

// Part 2
let x: any = 10;
console.log(x, typeof x);
x = "ten";
console.log(x, typeof x);
x = true;
console.log(x, typeof x);

// Part 3
const person = { name: "Guga", age: 27 } as const;
const updated = { ...person, age: 28 };
console.log(person);
console.log(updated);
