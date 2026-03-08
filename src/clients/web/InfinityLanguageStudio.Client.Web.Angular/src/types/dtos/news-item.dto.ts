import { DtoBase } from './basic/base.dto';

export interface NewsItemDto extends DtoBase {
    name: string;
    description: string;
    publishedDateTime: Date;
}
