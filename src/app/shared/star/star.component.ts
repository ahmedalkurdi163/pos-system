import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from "@angular/core";


@Component({
    selector: 'amzn-star',
    templateUrl: './star.component.html',
    styleUrls: ['./star.component.css']
})

export class StarComponent implements OnChanges {
    @Input() rating: number = 0;//هي مشان تحديد عدد النجوم المملوءة

    cropValue: number = 75; // Percentage of the star that is filled //هي مشان تحديد نسبة ملء النجمة

    //
    @Output() ratingClicked: EventEmitter<string> = new EventEmitter<string>(); //هي مشان تحديد حدث الضغط على النجمة تقدح قدح

    ngOnChanges(changes: SimpleChanges): void {
        this.cropValue = this.rating * 75 / 5; // Percentage of the star that is filled //هي مشان تحديد نسبة ملء النجمة

    }

    onClick(){
        this.ratingClicked.emit(this.rating.toString()); // Emit the event when the star is clicked //هي مشان تحديد حدث الضغط على النجمة تقدح قدح
    }
}