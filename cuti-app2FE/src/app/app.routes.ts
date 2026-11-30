import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { HomeComponent } from './pages/home/home.component';
import { LayoutComponent } from './components/layout/layout.component';
import { CutiDetailsComponent } from './pages/cuti-details/cuti-details.component';
import { ApprovalComponent } from './pages/approval/approval.component';

export const routes: Routes = [
    {
        path: "login",
        component: LoginComponent
    },
    {
        path: "",
        component: LayoutComponent
        ,
        children: [
            {
                path: "home",
                component: HomeComponent
            },
            {
                path: "cuti-details",
                component: CutiDetailsComponent
            },
            {
                path: "approval",
                component: ApprovalComponent
            },
        ]
    }
];
