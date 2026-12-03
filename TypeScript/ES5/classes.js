// // var keyword - functions , IIFE , Namespaces, Closure

// //ES5 - Class - Function -As-A-Class

// function Person(fname,lname,city){
//     this.firstName = fname;
//     this.lastname = lname;
//     this.city = city;
//     this.getPersonInfo = function(){
//         return "Person" + this.firstName +" "+this.lastname+" lives in city "+this.city+"!";
//     }
//     var _socialId;
// }

//Syntactic Sugar

class Person {

    constructor(fname,lname,city){
        this.firstName = fname;
        this.lastName = lname;
        this.city = city;
    }

    #_socialId;
    firstName;
    lastName;
    city;

    getPersonInfo(){
        return `Person ${this.firstName} ${this.lastName} lives in city ${this.city} !`
    }
}
var person = new Person('Prajwal','Chitle','Pune');