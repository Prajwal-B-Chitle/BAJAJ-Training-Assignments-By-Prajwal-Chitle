"use strict";
// function addition(a : number , b : number) : number{
//     return a + b;
// }
// function addition(a : number , b : number , c : number) : number{
//     return a + b + c;
// }
// console.log(addition(100,200));
//Default Parameters - They can appear anywhere in the parameters list  
// function salesNetProfit(cogs : number , expense : number , actualSales : number , gstPercent : number = 0) : number{
//     let gstAmount = (actualSales * gstPercent ) / 100;
//     return actualSales - (cogs + expense + gstAmount);
// }
//Optionaal Parameters - 
// function salesNetProfit(cogs : number , expense : number = 18000, actualSales : number , gstPercent? : number ) : number{
//     gstPercent = gstPercent?? 0;
//     let gstAmount = (actualSales * gstPercent ) / 100;
//     return actualSales - (cogs + expense + gstAmount);
// }
// console.log(`Bajaj Sales Net Profit is INR ${salesNetProfit(12000 , 13000 , 150000 , 18)} /-`)
// console.log(`Bajaj Sales Net Profit is INR ${salesNetProfit(12000 , 13000 , 150000 )} /-`)
// console.log(`Bajaj Sales Net Profit is INR ${salesNetProfit(12000 , undefined , 150000 )} /-`)
//REST Parameters - packs the comma Seperated values into an array. 
// There can be only one REST Parameter and it must be the last parameter in the functions parameter list
// function printBajajOffices(country : string , ...cities : string[]) : void{
//     console.log(`In Country - ${country} -`);
//     for (const city of cities) {
//         console.log(`Bajaj office is in ${city} !`);
//     }
// }
// printBajajOffices("India","Bengaaluru","Chennai","Hyderabad", "Pune");
// printBajajOffices("USA" , " New York" , "Chicago" , "Los Angeles");
var Employee = {
    employeeId: 2738,
    employeeName: 'Manish Sharma',
    department: 'IT',
    city: 'Bengaluru',
    getEmployeeDetails: function () {
        var employee = this;
        setTimeout(function () {
            console.log(employee.employeeId + '  ' + employee.employeeName + '  ' + employee.department + '  ' + employee.city);
        }, 2000);
    }
};
Employee.getEmployeeDetails();
//# sourceMappingURL=functions.js.map