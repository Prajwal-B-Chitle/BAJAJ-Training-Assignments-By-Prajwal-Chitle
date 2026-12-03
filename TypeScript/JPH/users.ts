import { BaseEntity } from "./base.js";
import { Posts } from "./posts.js";
import { Todos } from "./todos.js";

export class Geo {

    constructor(
        public lat: string,
        public lng: string
    ) {
    }

    getGeoInfo(): string {
        return `${this.lat}, ${this.lng}`;
    }
}

export class Address {

    constructor(
        public street: string,
        public suite: string,
        public city: string,
        public zipcode: string,
        public geo: Geo
    ) {
    }

    getAddressInfo(): string {
        return `${this.street}, ${this.city}, ${this.zipcode}`;
    }
}

export class Company {

    constructor(
        public name: string,
        public catchPhrase: string,
        public bs: string
    ) {
    }

    getCompanyInfo(): string {
        return this.name;
    }
}

export class Users extends BaseEntity {

    private _email: string;

    public posts: Posts[] = [];
    public todos: Todos[] = [];

    constructor(id: number, name: string);

    constructor(
        id: number,
        name: string,
        username: string,
        email: string,
        address: Address,
        phone: string,
        website: string,
        company: Company
    );

    constructor(
        id: number,
        public name: string,
        public username: string = "",
        email: string = "",
        public address: Address = new Address(
            "", "", "", "", new Geo("", "")
        ),
        public phone: string = "",
        public website: string = "",
        public company: Company = new Company("", "", "")
    ) {
        super(id);
        this._email = email;
    }

    get email(): string {
        return this._email;
    }

    set email(value: string) {
        this._email = value;
    }

    getUserInfo(): string {
        return this.address.city
            ? `${this.name} lives in ${this.address.city}`
            : this.name;
    }

    // Fetch User from JSONPlaceholder
    static async loadUser(id: number): Promise<Users> {

        let data = await Users.getById<Users>("users", id);

        let geo = new Geo(
            data.address.geo.lat,
            data.address.geo.lng
        );

        let address = new Address(
            data.address.street,
            data.address.suite,
            data.address.city,
            data.address.zipcode,
            geo
        );

        let company = new Company(
            data.company.name,
            data.company.catchPhrase,
            data.company.bs
        );

        return new Users(
            data.id,
            data.name,
            data.username,
            data.email,
            address,
            data.phone,
            data.website,
            company
        );
    }

    // Fetch Posts belonging to User
    async loadPosts(): Promise<void> {

        let data = await Posts.getAll<Posts>(
            `posts?userId=${this.id}`
        );

        this.posts = data.map(post =>
            new Posts(
                post.id,
                post.userId,
                post.title,
                post.body
            )
        );
    }

    // Fetch Todos belonging to User
    async loadTodos(): Promise<void> {

        let data = await Todos.getAll<Todos>(
            `todos?userId=${this.id}`
        );

        this.todos = data.map(todo =>
            new Todos(
                todo.id,
                todo.userId,
                todo.title,
                todo.completed
            )
        );
    }
}