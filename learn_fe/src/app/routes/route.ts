import { Routes } from "@angular/router";
import { Payment } from "../features/pages/payment/payment";
import { Success } from "../features/pages/success/success";
import { Cancel } from "../features/pages/cancel/cancel";

export const ROUTES: Routes = [
    {
        path:'',
        children:[
            {path:'', redirectTo:'payment' ,pathMatch:'full'},
            {path:'payment' ,component:Payment},
            { path: 'success', component: Success
             },
            { path: 'cancel', component: Cancel}
        ]
    }
]