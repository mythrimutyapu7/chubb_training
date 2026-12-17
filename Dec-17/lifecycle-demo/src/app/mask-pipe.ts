import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'mask'
})
export class MaskPipe implements PipeTransform {

  transform(value: string, visibleDigits: number = 4): string {

    if (!value) return '';

    if (value.length <= visibleDigits) return value;

    return '*'.repeat(value.length - visibleDigits)
      + value.slice(-visibleDigits);

  }

}