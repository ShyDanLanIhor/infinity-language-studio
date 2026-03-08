import { NewsItemDto } from '../dtos/news-item.dto';
import { ModelBase } from './basic/base.model';

export class NewsItemModel extends ModelBase implements NewsItemDto {
    name: string;
    description: string;
    publishedDateTime: Date;

    constructor() {
        super();
        this.name = '';
        this.description = '';
        this.publishedDateTime = new Date();
    }

    public static override fromDto(dto: NewsItemDto): NewsItemModel {
        const newsItem = new NewsItemModel();

        newsItem.id = dto.id;
        newsItem.name = dto.name;
        newsItem.description = dto.description;
        newsItem.publishedDateTime = dto.publishedDateTime;

        return newsItem;
    }
}
