import { BaseEntity } from "./base.js";

export class Comments extends BaseEntity {
    private _body: string;

    constructor(id: number, public postId: number, public name: string,
        public email: string, body: string) {
        super(id);
        this._body = body;
    }

    get body(): string {
        return this._body;
    }

    set body(value: string) {
        this._body = value;
    }

    getCommentInfo(): string {
        return `${this.name} - ${this.body}`;
    }
}
