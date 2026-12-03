//1) Var variables are not block scoped
//2) Variables and functions are hoisted 
//3) Re-Declaration of variables in the same scope is allowed

console.log("This is ES5 Basic Examples!");

var  companyName = "Bajaj Finserve Ltm.";

console.log(companyName);



var Customer = {
    customerId : 2378,
    contactName : "Manisha Sharma",
    city : "Delhi"
};

// console.log("Customer Id : "+ Customer.customerId +" with the name " + Customer.contactName+" is from" +Customer.city);


console.log("Customer Id %d with the name %s is from %s",Customer.customerId , Customer.contactName , Customer.city);