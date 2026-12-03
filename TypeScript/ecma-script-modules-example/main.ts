console.log("Main Module Started!");


import { square } from './app/advance-math';
import basicMathMessage ,{addition,subtraction,multiplication,division} from './app/basic-math'
import Customer from './app/customer'


console.log(basicMathMessage());
console.log(`Addition - ${addition(100,200)}`);
console.log(`subtraction - ${subtraction(500,200)}`);
console.log(`multiplication - ${multiplication(10,450)}`);
console.log(`division - ${division(1000,200)}`);
console.log(`square from main - ${square(67)}`);


const c1 = new Customer("Prajwal" , "Chitle" , "Pune");
console.log(c1.getPersonInfo());
const c2 = new Customer("Alisha" , "B." , "Pune");
console.log(c2.getPersonInfo());

console.log("Main Module is Ended!")