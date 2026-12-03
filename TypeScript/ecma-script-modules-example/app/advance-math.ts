console.log("Advance Module Started!");


export default function basicMathModuleMessage() : string{
    return "I am Coming from advance Math Module";
}

export function square(num : number): number{
    return num * num;
}

function squareRoot(num : number) : number{
    return Math.sqrt(num);
}

console.log("Advance Module is Ended!")