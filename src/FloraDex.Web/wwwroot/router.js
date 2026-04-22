import { createRouter, createWebHashHistory } from 'vue-router';

import HomeView from './views/homeview.js'
import PlantInfoView from './views/plantInfoView.js'

const authRoutes = [
  // { path: '/login', component: Login },
]

const profileRoutes = [
  // { path: '/profile', component: Profile },
  // { path: '/profile/:email', component: Profile },
]

const collectionRoutes = [
  // { path: '/details/:id/', component: Details },
  { path: '/', component: HomeView },
  { path: '/plantinfo', component: PlantInfoView },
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
//   const { data: { user } } = await supabase.auth.getUser()

//   // All auth routes are public
//   const publicPaths = authRoutes.map(r => r.path)

//   const alwaysPublic = []
//   const allowedPaths = [...publicPaths, ...alwaysPublic]

//   const isPublic = allowedPaths.some(path => to.path.startsWith(path))

//   if (!user && !isPublic) {
//     next('/login')
//   } else {
//     next()
//   }
 next()
})

export { router }