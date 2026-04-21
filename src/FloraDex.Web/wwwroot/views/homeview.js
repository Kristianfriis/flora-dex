export default {
    template: /*html*/`
     <ion-page>
       <ion-header>
        <ion-toolbar>
          <ion-buttons slot="start">
            <ion-menu-button></ion-menu-button>
          </ion-buttons>
          <ion-title>FloraDex Scanner</ion-title>
           <ion-buttons slot="end">
            <ion-button>
              <ion-icon slot="icon-only" name="refresh-outline"></ion-icon>
            </ion-button>
          </ion-buttons>
        </ion-toolbar>
      </ion-header>

      <ion-content> 
        <div class="video-wrapper">
        <video ref="video" autoplay playsinline></video>
        <div class="scan-target"></div>
      </div>

      <ion-fab vertical="bottom" horizontal="center" slot="fixed">
        <ion-fab-button color="light" @click="capture">
          <ion-icon name="camera-outline"></ion-icon>
        </ion-fab-button>
      </ion-fab>
      
     <canvas ref="canvas" style="display: none;"></canvas>
</ion-content> 
    </ion-page>
  `,
    setup() { },
    data() {
        return {
            video: null,
            canvas: null,
            stream: null
        }
    },
    async mounted() {
        try {
            this.stream = await navigator.mediaDevices.getUserMedia({
                video: { facingMode: 'environment', width: { ideal: 1280 } },
                audio: false
            });
            if (video.value) video.value.srcObject = stream;
        } catch (err) {
            // const alert = await alertController.create({
            //   header: 'Camera Error',
            //   message: 'Please enable camera permissions to use FloraDex.',
            //   buttons: ['OK']
            // });
            // await alert.present();
            console.log(err)
        }
    },
    methods: {
        async capture() {
            if (!video.value || !canvas.value) return;

            const loader = await loadingController.create({ message: 'Identifying...' });
            await loader.present();

            const context = canvas.value.getContext('2d');
            canvas.value.width = video.value.videoWidth;
            canvas.value.height = video.value.videoHeight;
            context?.drawImage(video.value, 0, 0);

            canvas.value.toBlob(async (blob) => {
                if (blob) {
                    await sendToBackend(blob);
                }
                loader.dismiss();
            }, 'image/jpeg', 0.8);
        },
        async sendToBackend(imageBlob) {
            const formData = new FormData();
            formData.append('file', imageBlob, 'plant.jpg');

            try {
                const response = await fetch('https://your-flora-dex-api.azurewebsites.net/identify', {
                    method: 'POST',
                    // If using Supabase, pass the token:
                    // headers: { 'Authorization': `Bearer ${token}` },
                    body: formData
                });

                const data = await response.json();
                // Navigate to results or show modal
                console.log("Gemini ID:", data);
            } catch (error) {
                console.error("Upload failed", error);
            }
        }
    },
}