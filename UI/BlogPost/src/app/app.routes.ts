import { Routes } from '@angular/router';
import { Home } from './features/public/home/home';
import { BlogDetails } from './features/public/blog-details/blog-details';
import { CategoryList } from './features/category/category-list/category-list';
import { AddCategory } from './features/category/add-category/add-category';
import { EditCategory } from './features/category/edit-category/edit-category';
import { BlogList } from './features/blog-post/blog-list/blog-list';
import { AddBlog } from './features/blog-post/add-blog/add-blog';
import { EditBlog } from './features/blog-post/edit-blog/edit-blog';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { ForgotPassword } from './features/auth/forgot-password/forgot-password';
import { ResetPassword } from './features/auth/reset-password/reset-password';
import { authGuard } from './features/auth/guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    component: Home,
  },
  {
    path: 'login',
    component: Login,
  },
  {
    path: 'register',
    component: Register,
  },
  {
    path: 'forgot-password',
    component: ForgotPassword,
  },
  {
    path: 'reset-password',
    component: ResetPassword,
  },
  {
    path: 'blog/:url',
    component: BlogDetails,
  },
  {
    path: 'admin/categories',
    component: CategoryList,
    canActivate: [authGuard],
  },
  {
    path: 'admin/categories/add-category',
    component: AddCategory,
    canActivate: [authGuard],
  },
  {
    path: 'admin/categories/:id/edit',
    component: EditCategory,
    canActivate: [authGuard],
  },
  {
    path: 'admin/blogs',
    component: BlogList,
    canActivate: [authGuard],
  },
  {
    path: 'admin/blogs/add-blog',
    component: AddBlog,
    canActivate: [authGuard],
  },
  {
    path: 'admin/blogs/:id/edit',
    component: EditBlog,
    canActivate: [authGuard],
  },
];
