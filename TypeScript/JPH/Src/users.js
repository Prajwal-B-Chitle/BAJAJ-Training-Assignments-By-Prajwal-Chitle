"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Users = exports.Company = exports.Address = exports.Geo = void 0;
const base_js_1 = require("./base.js");
const posts_js_1 = require("./posts.js");
const todos_js_1 = require("./todos.js");
class Geo {
    lat;
    lng;
    constructor(lat, lng) {
        this.lat = lat;
        this.lng = lng;
    }
    getGeoInfo() {
        return `${this.lat}, ${this.lng}`;
    }
}
exports.Geo = Geo;
class Address {
    street;
    suite;
    city;
    zipcode;
    geo;
    constructor(street, suite, city, zipcode, geo) {
        this.street = street;
        this.suite = suite;
        this.city = city;
        this.zipcode = zipcode;
        this.geo = geo;
    }
    getAddressInfo() {
        return `${this.street}, ${this.city}, ${this.zipcode}`;
    }
}
exports.Address = Address;
class Company {
    name;
    catchPhrase;
    bs;
    constructor(name, catchPhrase, bs) {
        this.name = name;
        this.catchPhrase = catchPhrase;
        this.bs = bs;
    }
    getCompanyInfo() {
        return this.name;
    }
}
exports.Company = Company;
class Users extends base_js_1.BaseEntity {
    name;
    username;
    address;
    phone;
    website;
    company;
    _email;
    posts = [];
    todos = [];
    constructor(id, name, username = "", email = "", address = new Address("", "", "", "", new Geo("", "")), phone = "", website = "", company = new Company("", "", "")) {
        super(id);
        this.name = name;
        this.username = username;
        this.address = address;
        this.phone = phone;
        this.website = website;
        this.company = company;
        this._email = email;
    }
    get email() {
        return this._email;
    }
    set email(value) {
        this._email = value;
    }
    getUserInfo() {
        return this.address.city
            ? `${this.name} lives in ${this.address.city}`
            : this.name;
    }
    // Fetch User from JSONPlaceholder
    static async loadUser(id) {
        let data = await Users.getById("users", id);
        let geo = new Geo(data.address.geo.lat, data.address.geo.lng);
        let address = new Address(data.address.street, data.address.suite, data.address.city, data.address.zipcode, geo);
        let company = new Company(data.company.name, data.company.catchPhrase, data.company.bs);
        return new Users(data.id, data.name, data.username, data.email, address, data.phone, data.website, company);
    }
    // Fetch Posts belonging to User
    async loadPosts() {
        let data = await posts_js_1.Posts.getAll(`posts?userId=${this.id}`);
        this.posts = data.map(post => new posts_js_1.Posts(post.id, post.userId, post.title, post.body));
    }
    // Fetch Todos belonging to User
    async loadTodos() {
        let data = await todos_js_1.Todos.getAll(`todos?userId=${this.id}`);
        this.todos = data.map(todo => new todos_js_1.Todos(todo.id, todo.userId, todo.title, todo.completed));
    }
}
exports.Users = Users;
//# sourceMappingURL=users.js.map