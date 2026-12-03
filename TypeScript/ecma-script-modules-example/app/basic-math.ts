console.log("Basic Math Module Started!");

import advanceMathMessage, {square} from './advance-math'

export default function basicMathModuleMessage() : string{
    return "I am Coming from basic Math Module";
}

function addition(num1:number , num2:number):number{
    return num1 + num2;
}
function subtraction(num1:number , num2:number):number{
    return num1 - num2;
}
function multiplication(num1:number , num2:number):number{
    return num1 * num2;
}
function division(num1:number , num2:number):number{
    return num1 / num2;
}

console.log(advanceMathMessage());
console.log(`Sqaure od 67 is ${square(67)}`);

export{addition , multiplication ,subtraction ,division}

console.log("Basic Math Module is Ended!")