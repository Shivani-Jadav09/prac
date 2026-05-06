import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
@Component({
  selector: 'app-payment',
  imports: [FormsModule],
  templateUrl: './payment.html',
  styleUrl: './payment.css',
})
export class Payment {
  amount: number = 0;
  constructor(private http: HttpClient) {}
pay() {
  this.http.post<any>('http://localhost:5069/api/User/create-session',
    {
      amount:this.amount*100
    }
  ).subscribe({
    next:(res)=>{
      window.location.href=res.url;
    },
    error:()=>{
      alert("Payment failed");
    }
  });
}

}
