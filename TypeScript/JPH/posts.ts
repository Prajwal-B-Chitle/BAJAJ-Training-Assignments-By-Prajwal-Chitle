import { UserContent } from "./base.js";
import { Comments } from "./comments.js";

export class Posts extends UserContent {

    public comments: Comments[] = [];

    constructor(
        id: number,
        userId: number,
        title: string,
        public body: string
    ) {
        super(id, userId, title);
    }

    getPostInfo(): string {
        return `${this.title} - ${this.body}`;
    }

    async loadComments(): Promise<void> {

        let data = await Comments.getAll<Comments>(
            `comments?postId=${this.id}`
        );

        this.comments = data.map(comment =>
            new Comments(
                comment.id,
                comment.postId,
                comment.name,
                comment.email,
                comment.body
            )
        );
    }
}