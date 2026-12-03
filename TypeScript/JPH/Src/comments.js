"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Comments = void 0;
const base_js_1 = require("./base.js");
class Comments extends base_js_1.BaseEntity {
    postId;
    name;
    email;
    _body;
    constructor(id, postId, name, email, body) {
        super(id);
        this.postId = postId;
        this.name = name;
        this.email = email;
        this._body = body;
    }
    get body() {
        return this._body;
    }
    set body(value) {
        this._body = value;
    }
    getCommentInfo() {
        return `${this.name} - ${this.body}`;
    }
}
exports.Comments = Comments;
//# sourceMappingURL=comments.js.map