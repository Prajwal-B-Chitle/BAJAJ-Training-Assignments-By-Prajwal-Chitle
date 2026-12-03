//Type Inference - TypeScript will automatically choose the type of the 
// variable upon initialization and retain that type througoutthe program.
let x="100";
x="Prajwaal Chtile";
// x=[];
// x=true;


//Type Anotations - 
let y : number | boolean;
y=100;
y = true;
// y = [];

function addition( a : number , b : number ) : number {
    return a + b;
}

function hrMessage(message : string) : void {
    console.log(message)
}