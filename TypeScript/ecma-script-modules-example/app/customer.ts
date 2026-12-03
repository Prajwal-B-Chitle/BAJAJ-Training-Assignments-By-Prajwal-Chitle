console.log("Customer Module Started!");

import BajajPerson from './person';

export default class Customer extends BajajPerson{
    constructor(fname : string , lname : string , city : string){
        super(fname , lname , city);
        console.log('Customer class Constructor Executed')
    }
}

// export default new Customer("No Name" , "No NAme" , "No City");

console.log("Customer Module is Ended!")