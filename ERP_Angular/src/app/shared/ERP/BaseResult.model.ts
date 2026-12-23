import { Base } from './Base.model';

export class BaseResult extends Base {
  StatusCode?: number;
  Message?: string;
  Note?: string;
  BaseModel?: Base;
  List?: Base[];
  ListFilter?: Base[];
  SearchString?: string;
  Count?: number;
  Count01?: number;
  IsCheck?: boolean;
  List01?: Base[];
  List02?: Base[];
  List03?: Base[];
  List04?: Base[];
  List05?: Base[];
}
