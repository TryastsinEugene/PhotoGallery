import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.jsx'
import { createBrowserRouter, RouterProvider } from 'react-router-dom';

import Register from './assets/components/Register.jsx';
import Login from './assets/components/Login.jsx';
import Images from './assets/components/Images.jsx';
import MyAlbums from './assets/components/MyAlbums.jsx';
import MyImages from './assets/components/MyImages.jsx';

const router = createBrowserRouter([
  {
    path: '/',
    element: <App />
  },
  {
    path: '/login',
    element: <Login />
  },
  {
    path: '/register',
    element: <Register />
  },
  {
    path: 'albums/:id/images',
    element: <Images />
  },
  {
    path: '/:id/albums',
    element: <MyAlbums />
  },
   {
    path: '/:userId/albums/:albumId/images',
    element: <MyImages />
  }
])

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <RouterProvider router={router} />
  </StrictMode>,
)
