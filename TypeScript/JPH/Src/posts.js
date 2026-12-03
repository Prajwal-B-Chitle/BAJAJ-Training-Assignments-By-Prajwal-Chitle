"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Posts = void 0;
const base_js_1 = require("./base.js");
const comments_js_1 = require("./comments.js");
class Posts extends base_js_1.UserContent {
    body;
    comments = [];
    constructor(id, userId, title, body) {
        super(id, userId, title);
        this.body = body;
    }
    getPostInfo() {
        return `${this.title} - ${this.body}`;
    }
    async loadComments() {
        let data = await comments_js_1.Comments.getAll(`comments?postId=${this.id}`);
        this.comments = data.map(comment => new comments_js_1.Comments(comment.id, comment.postId, comment.name, comment.email, comment.body));
    }
}
exports.Posts = Posts;
//# sourceMappingURL=posts.js.map