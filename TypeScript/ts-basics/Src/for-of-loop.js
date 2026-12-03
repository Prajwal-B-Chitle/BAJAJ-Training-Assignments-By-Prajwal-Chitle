"use strict";
const Offices = ["Bengaluru", "Chennai", "Hyderabad", "Pune"];
for (let i = 0; i < Offices.length; i++) {
    if (Offices[i] === "Hyderabad")
        break;
    console.log(`Bajaj Office is in ${Offices[i]} !`);
}
console.log('');
Offices.forEach(function (Office) {
    if (Office === "Hyderabad")
        return;
    console.log(`Bajaj Auto Office is in ${Office}`);
});
console.log('');
for (const Office of Offices) {
    if (Office === "Hyderabad")
        break;
    console.log(`Bajaj Loan office is in ${Office} !`);
}
console.log(`Internal Working of for-of loop !`);
let item = Offices[Symbol.iterator]();
// item.next();
console.log(item.next());
console.log(item.next());
console.log(item.next());
console.log(item.next());
console.log(item.next());
//# sourceMappingURL=for-of-loop.js.map