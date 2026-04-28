import { createRouter, createWebHashHistory, createWebHistory } from 'vue-router';
import { supabase } from './Services/supabase.js'

import HomeView from './views/homeview.js'
import PlantInfoView from './views/plantInfoView.js'
import GardenView from './views/gardenView.js'

import Login from './views/auth/Login.js'
import Signup from './views/auth/Signup.js'
import ResetPassword from './views/auth/ResetPassword.js'
import Confirm from './views/auth/Confirm.js'
import Profile from './views/auth/Profile.js'
import UpdatePassword from './views/auth/updatePassword.js'

const authRoutes = [
  { path: '/login', component: Login },
  { path: '/signup', component: Signup },
  { path: '/reset', component: ResetPassword },
  { path: '/confirm', component: Confirm },
  { path: '/update-password', component: UpdatePassword },
]

const profileRoutes = [
  { path: '/profile', component: Profile },
  { path: '/profile/:email', component: Profile },
]

const collectionRoutes = [
  // { path: '/details/:id/', component: Details },
  { path: '/', component: HomeView },
  { path: '/plantinfo', component: PlantInfoView },
  { path: '/plantinfo/:id', component: PlantInfoView },
  { path: '/garden', component: GardenView },
]

const utilityRoutes = [
]

const routes = [
  ...authRoutes,
  ...profileRoutes,
  ...collectionRoutes,
  ...utilityRoutes,
]

const router = createRouter({
  history: createWebHashHistory(),
  routes
})

router.beforeEach(async (to, from, next) => {
    const { data: { user } } = await supabase.auth.getUser()

    // All auth routes are public
    const publicPaths = authRoutes.map(r => r.path)

    const alwaysPublic = []
    const allowedPaths = [...publicPaths, ...alwaysPublic]

    const isPublic = allowedPaths.some(path => to.path.startsWith(path))

    if (!user && !isPublic) {
      next('/login')
    } else {
      next()
    }
  next()
})

export { router }