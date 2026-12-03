// var Employee ={
//     employeeId : 2738,
//     employeeName : 'Manish Sharma',
//     department :'IT',
//     city : 'Bengaluru',
//     getEmployeeDetails:function(){
       
//         setTimeout(()=>{
//             console.log(this.employeeId + '  ' + this .employeeName + '  ' + this.department +'  '+this.city);
//         },2000);
//     }
// }
// Employee.getEmployeeDetails();


const logger =()=> console.log(`This is a logger dated at - ${new Date()}!`);
logger();

const square = (num :number):number => num*num;
console.log(`Square of 24 is ${square(24)}`);

const bajajPuneSalesNetProfit = (cogs:number , expense : number , actualSales : number , gstPercent : number) : number=> {
    const gstAmount = (actualSales * gstPercent) / 100;
    return actualSales - (cogs + expense + gstAmount);

}

console.log(`Pune Sales Net profit - INR ${bajajPuneSalesNetProfit(12000 , 13000 , 150000 , 18)}/-`);