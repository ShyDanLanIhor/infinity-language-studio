import { Routes } from '@angular/router';
import { HomeComponent } from './components/pages/main/home/home.component';
import { RegisterComponent } from './components/pages/auth/register/register.component';
import { LogInComponent } from './components/pages/auth/log-in/log-in.component';
import { NotFoundComponent } from './components/pages/common/not-found/not-found.component';
import { ConfirmEmailComponent } from './components/pages/auth/confirm-email/confirm-email.component';
import { ProfileComponent } from './components/pages/models/user/profile/profile.component';
import { queryParamsGuard } from './guards/query-params/query-params.guard';
import { authGuard } from './guards/auth/auth.guard';
import { UserLessonsComponent } from './components/pages/models/lesson/user-lessons/user-lessons.component';
import {
    ROLE_ADMINISTRATOR,
    ROLE_STUDENT,
    ROLE_TEACHER,
} from '../types/models/app-role.model';
import { CreateLessonComponent } from './components/pages/models/lesson/create-lesson/create-lesson.component';
import { EditLessonComponent } from './components/pages/models/lesson/edit-lesson/edit-lesson.component';
import { UserLessonTemplatesComponent } from './components/pages/models/lesson-template/user-lesson-templates/user-lesson-templates.component';
import { CreateLessonTemplateComponent } from './components/pages/models/lesson-template/create-lesson-template/create-lesson-template.component';
import { EditLessonTemplateComponent } from './components/pages/models/lesson-template/edit-lesson-template/edit-lesson-template.component';
import { NewsListComponent } from './components/pages/models/news/news-list/news-list.component';
import { CreateNewsItemComponent } from './components/pages/models/news/create-news-item/create-news-item.component';
import { EditNewsItemComponent } from './components/pages/models/news/edit-news-item/edit-news-item.component';
import { UsersComponent } from './components/pages/models/user/users/users.component';
import { AboutComponent } from './components/pages/main/about/about.component';
import { CreateAppPersonComponent } from './components/pages/models/app-person/create-app-person/create-app-person.component';
import { EditAppPersonComponent } from './components/pages/models/app-person/edit-app-person/edit-app-person.component';
import { CreateUserByRoleComponent } from './components/pages/models/user/create-user-by-role/create-user-by-role.component';
import { ForgotPasswordComponent } from './components/pages/auth/forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './components/pages/auth/reset-password/reset-password.component';

export const routes: Routes = [
    // Main
    {
        path: '',
        title: 'Home',
        component: HomeComponent,
    },
    {
        path: 'about',
        title: 'About',
        component: AboutComponent,
    },
    // Auth
    {
        path: 'log-in',
        title: 'Log In',
        component: LogInComponent,
    },
    {
        path: 'register',
        title: 'Register',
        component: RegisterComponent,
        canActivate: [queryParamsGuard],
        data: {
            queryParams: [{ key: 'role', value: ROLE_STUDENT }],
        },
    },
    {
        path: 'forgot-password',
        title: 'Forgot Password',
        component: ForgotPasswordComponent,
    },
    {
        path: 'reset-password',
        title: 'Reset Password',
        component: ResetPasswordComponent,
        data: {
            queryParams: [
                { key: 'userId', value: undefined },
                { key: 'token', value: undefined },
            ],
        },
    },
    {
        path: 'confirm-email',
        title: 'Confirm Email',
        component: ConfirmEmailComponent,
        canActivate: [queryParamsGuard],
        data: {
            queryParams: [
                { key: 'email', value: undefined },
                { key: 'token', value: undefined },
            ],
        },
    },
    // Users
    {
        path: 'user/users',
        title: 'Users',
        component: UsersComponent,
        canActivate: [authGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR],
        },
    },
    {
        path: 'user/create-user-by-role',
        title: 'Create User By Role',
        component: CreateUserByRoleComponent,
        canActivate: [authGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR],
            queryParams: [{ key: 'role', value: ROLE_TEACHER }],
        },
    },
    {
        path: 'profile',
        title: 'Profile',
        component: ProfileComponent,
        canActivate: [authGuard],
    },
    // App People
    {
        path: 'app-person/create-app-person',
        title: 'Create App Person',
        component: CreateAppPersonComponent,
        canActivate: [authGuard],
    },
    {
        path: 'app-person/edit-app-person',
        title: 'Edit App Person',
        component: EditAppPersonComponent,
        canActivate: [authGuard],
    },
    // Lessons
    {
        path: 'lesson/user-lessons',
        title: 'User Lessons',
        component: UserLessonsComponent,
        canActivate: [authGuard],
    },
    {
        path: 'lesson/create-lesson',
        title: 'Create Lesson',
        component: CreateLessonComponent,
        canActivate: [authGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR, ROLE_TEACHER],
        },
    },
    {
        path: 'lesson/edit-lesson',
        title: 'Edit Lesson',
        component: EditLessonComponent,
        canActivate: [authGuard, queryParamsGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR, ROLE_TEACHER],
            queryParams: [{ key: 'id', value: undefined }],
        },
    },
    // Lesson templates
    {
        path: 'lesson-template/user-lesson-templates',
        title: 'User Lesson Templates',
        component: UserLessonTemplatesComponent,
        canActivate: [authGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR, ROLE_TEACHER],
        },
    },
    {
        path: 'lesson-template/create-lesson-template',
        title: 'Create Lesson Template',
        component: CreateLessonTemplateComponent,
        canActivate: [authGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR, ROLE_TEACHER],
        },
    },
    {
        path: 'lesson-template/edit-lesson-template',
        title: 'Edit Lesson Template',
        component: EditLessonTemplateComponent,
        canActivate: [authGuard, queryParamsGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR, ROLE_TEACHER],
            queryParams: [{ key: 'id', value: undefined }],
        },
    },
    // News
    {
        path: 'news',
        title: 'News',
        component: NewsListComponent,
    },
    {
        path: 'news/create-news-item',
        title: 'Create News Item',
        component: CreateNewsItemComponent,
        canActivate: [authGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR],
        },
    },
    {
        path: 'news/edit-news-item',
        title: 'Edit News Item',
        component: EditNewsItemComponent,
        canActivate: [authGuard, queryParamsGuard],
        data: {
            roles: [ROLE_ADMINISTRATOR],
            queryParams: [{ key: 'id', value: undefined }],
        },
    },
    // Common
    {
        path: 'not-found',
        component: NotFoundComponent,
    },
    // Other
    {
        path: '**',
        redirectTo: 'not-found',
    },
];
