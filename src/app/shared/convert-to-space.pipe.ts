//Custom pipe

import { Pipe, PipeTransform } from "@angular/core";

@Pipe({
    name: 'convertToSpace'  // Pipe name used in templates
})
export class ConvertToSpacePipe implements PipeTransform {
    transform(value: any, ...args: any[]) {
       return value.replace(args[0], ' '); // Replace hyphens with spaces
    }   

}