import { toastController } from '@ionic/core';

export default {
    name: "GardenView",
    template: /*html*/`
    <ion-page>
      <ion-header>
        <ion-toolbar>
          <ion-buttons slot="start">
            <ion-menu-button></ion-menu-button>
          </ion-buttons>
          <ion-title>Your Garden</ion-title>
          <ion-progress-bar type="indeterminate" v-if="loading"></ion-progress-bar>
        </ion-toolbar>
      </ion-header>

      <ion-content>
        <ion-refresher slot="fixed" @ionRefresh="handleRefresh($event)">
          <ion-refresher-content></ion-refresher-content>
        </ion-refresher>

        <ion-list lines="inset">
          <ion-list-header>
            <ion-label>My Collection</ion-label>
          </ion-list-header>

          <ion-item v-for="plant in plants" :key="plant.id" button @click="goToPlant(plant.id)">
            <ion-icon name="leaf-outline" slot="start" color="success"></ion-icon>
            <ion-label>
              <h2>{{ plant.plantName }}</h2>
              <p>Click to view care details</p>
            </ion-label>
            <ion-icon name="chevron-forward-outline" slot="end" color="medium"></ion-icon>
          </ion-item>
        </ion-list>

        <div v-if="plants.length === 0 && !loading" class="ion-padding ion-text-center">
          <p>No plants found in your garden yet.</p>
        </div>
      </ion-content>
    </ion-page>
  `,
    data() {
        return {
            plants: [],
            loading: false
        }
    },
    async mounted() {
        await this.fetchPlants();
    },
    methods: {
        async fetchPlants() {
            this.loading = true;
            try {
                const response = await fetch('/plant/lookup');
                if (!response.ok) {
                    const toast = await toastController.create({
                        message: 'Error fetching plants.',
                        duration: 3000,
                        color: 'danger',
                        buttons: [{
                            text: 'Dismiss',
                            role: 'cancel'
                        }]
                    });
                    await toast.present();
                }
                this.plants = await response.json();
            } catch (error) {
                const toast = await toastController.create({
                    message: 'Error fetching plants.',
                    duration: 3000,
                    color: 'danger',
                    buttons: [{
                        text: 'Dismiss',
                        role: 'cancel'
                    }]
                });
                await toast.present();
                console.error("Error fetching plants:", error);
            }
            this.loading = false;
        },
        async handleRefresh(event) {
            await this.fetchPlants();
            event.target.complete();
        },
        goToPlant(id) {
            // Programmatic routing to your PlantInfoView
            this.$router.push(`/plantinfo/${id}`);
        }
    }
};