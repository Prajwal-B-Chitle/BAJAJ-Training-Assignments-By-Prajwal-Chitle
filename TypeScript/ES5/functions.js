/*function add(a){
    return a + 1000;
}
function add(a , b){
    return a + b;
}
function add(a , b , c){
    console.log(a)
    console.log(b)
    console.log(c)
    return a + b + c;
}

console.log(add(500));
console.log(add(500,500));
console.log(add(500,500,500));
console.log(add(500,500,500,500));


function add(a,b,c){
    if(!a)
        a = 0;
    if(!b)
        b = 0;
    if(!c)
        c = 0;
    return a+b+c;
}
console.log(add(500));
console.log(add(500,500));
console.log(add(500,500,500));
console.log(add(500,500,500,500));
*/

function add(){
   if( arguments.length===1 ) return arguments[0];
   if( arguments.length===2 ) return arguments[0] + arguments[1];
   if( arguments.length===3 ) return arguments[0] + arguments[1] + arguments[2];
   if( arguments.length > 3 ) return arguments[0] + arguments[1] + arguments[2];
}

console.log(add(500));
console.log(add(500,500));
console.log(add(500,500,500));
console.log(add(500,500,500,500));