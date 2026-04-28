import { createApp } from 'vue'
import { IonicVue } from "@ionic/ionicvue"
import { menuController } from "@ionic/core"
import { router } from './router.js'

import { ProfileService } from './Services/profile-service.js';

import { supabase } from './Services/supabase.js';

const { data: { user } } = await supabase.auth.getUser()
console.log(user)

const App = {
  data() {
    return {
      //store,
      version: globalThis.appConfig.version
    }
  },
  created() {
    ProfileService.getLanguage();

    // supabase.auth.onAuthStateChange((event, session) => {
    //   console.log("Auth Event:", event);

    //   // 'INITIAL_SESSION' happens when the app first loads
    //   // 'SIGNED_IN' happens when they click the invite link
    //   if (event === 'SIGNED_IN' || event === 'PASSWORD_RECOVERY' || event === 'INITIAL_SESSION') {

    //     // If the URL contains "type=invite" or "type=recovery"
    //     // Supabase sets the event, but we check if we need to force a password set
    //     const isInvite = window.location.hash.includes('type=invite');
    //     const isRecovery = window.location.hash.includes('type=recovery');

    //     if (isInvite || isRecovery) {
    //       router.push('/update-password');
    //     }
    //   }
    // });
  },
  methods: {
    back() {
      history.back();
      this.store.showBackButton = false;
    },
    navigate(path) {
      router.push(path);
      menuController.close();
    },
    async logout() {
      // this.store.user = null;
      // this.store.isAuthenticated = false;
      // await supabase.auth.signOut()
      // await UserService.clearCache();
      router.push('/login');
      menuController.close();
    }
  },
  template:/*html*/`
        <ion-app>
          <!-- Side Menu -->
          <ion-menu content-id="main-content" swipeGesture="true">
            <ion-header>
              <ion-toolbar>
                <ion-title>Menu</ion-title>
              </ion-toolbar>
            </ion-header>
            <ion-content>
              <ion-list>
                <ion-item button @click="navigate('/')" lines="full">
                    <ion-icon name="list-circle" slot="start"></ion-icon>
                    <ion-label>Scan</ion-label>
                </ion-item>
                <ion-item button @click="navigate('/garden')" lines="full">
                    <ion-icon name="leaf-outline" slot="start"></ion-icon>
                    <ion-label>Garden</ion-label>
                </ion-item>
                <ion-item button @click="navigate('/profile')" lines="full">
                <ion-icon name="person-circle" slot="start"></ion-icon>
                    <ion-label>Profile</ion-label>
                    </ion-item>
                <ion-item button @click="logout" lines="full">
                    <ion-icon name="log-out" slot="start"></ion-icon>
                    <ion-label>Logout</ion-label>
                </ion-item>
              </ion-list>
            </ion-content>
            <ion-footer>
            <ion-note class="ion-padding">version {{ version }}</ion-note>
            </ion-footer>
          </ion-menu>

          <!-- Main Content -->
        <div class="ion-page" id="main-content">
          <router-view></router-view>
        </div>
        </ion-app>
      `
}

var app = createApp(App);

app.config.compilerOptions.isCustomElement = (tag) => {
  return tag.startsWith('ion-');
};

app.use(IonicVue);
app.use(router);
app.mount('#app');