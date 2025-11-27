<template>
  <div class="cam-player">
    <!-- Header -->
    <div class="cam-header">
      <div class="cam-title">
        <span class="cam-name">{{ title }}</span>
        <span v-if="isLive" class="cam-live">LIVE</span>
      </div>
      <div class="cam-status">
        <span :class="['cam-dot', isPlaying ? 'online' : 'offline']"></span>
        <span class="cam-status-text">
          {{ statusText }}
        </span>
      </div>
    </div>

    <!-- Video -->
    <div ref="wrapper" class="cam-video-wrapper" @click="togglePlay">
      <video ref="videoEl" class="cam-video" playsinline muted></video>

      <!-- overlay ปุ่ม play ตอนหยุด -->
      <div v-if="!isPlaying" class="cam-overlay-play">▶</div>

      <!-- overlay loading / error -->
      <div v-if="loading" class="cam-overlay-message">Connecting…</div>
      <div v-else-if="lastError" class="cam-overlay-message error">
        Error: {{ lastError }}
      </div>
    </div>

    <!-- Controls -->
    <div class="cam-controls">
      <button class="cam-btn" type="button" @click.stop="togglePlay">
        {{ isPlaying ? 'Pause' : 'Play' }}
      </button>

      <button class="cam-btn" type="button" @click.stop="reloadStream">
        Reload
      </button>

      <button class="cam-btn" type="button" @click.stop="enterFullscreen">
        Fullscreen
      </button>
    </div>
  </div>
</template>

<script>
import Hls from 'hls.js';

export default {
  name: 'CamPlayer',
  props: {
    src: { type: String, required: true }, // HLS URL เช่น http://localhost:8899/cam01.m3u8
    title: { type: String, default: 'Camera 01' },
    isLive: { type: Boolean, default: true },
    autoPlay: { type: Boolean, default: true },
  },
  data() {
    return {
      hls: null,
      isPlaying: false,
      loading: true,
      lastError: '',
    };
  },
  computed: {
    statusText() {
      if (this.lastError) return 'Error';
      if (this.loading) return 'Connecting…';
      return this.isPlaying ? 'Streaming' : 'Paused';
    },
  },
  mounted() {
    this.initPlayer();
  },
  beforeUnmount() {
    this.destroyPlayer();
  },
  methods: {
    initPlayer() {
      const video = this.$refs.videoEl;
      if (!video) return;

      this.destroyPlayer();
      this.loading = true;
      this.lastError = '';
      this.isPlaying = false;

      // ถ้า browser เล่น HLS ได้ native (Safari)
      if (video.canPlayType('application/vnd.apple.mpegurl')) {
        video.src = this.src;
        this.attachVideoEvents(video);

        if (this.autoPlay) {
          video.play().catch(() => {
            this.loading = false;
          });
        }
      }
      // อื่น ๆ ใช้ hls.js
      else if (Hls.isSupported()) {
        this.hls = new Hls({
          enableWorker: true,
          lowLatencyMode: true,
        });

        this.hls.loadSource(this.src);
        this.hls.attachMedia(video);

        this.hls.on(Hls.Events.MANIFEST_PARSED, () => {
          this.loading = false;
          if (this.autoPlay) {
            video.play().catch(() => {
              this.isPlaying = false;
            });
          }
        });

        this.hls.on(Hls.Events.ERROR, (_, data) => {
          if (data.fatal) {
            this.lastError = data.type || 'fatal error';
            this.loading = false;
            this.isPlaying = false;
          }
        });

        this.attachVideoEvents(video);
      } else {
        this.lastError = 'HLS not supported in this browser';
        this.loading = false;
      }
    },

    attachVideoEvents(video) {
      video.addEventListener('playing', () => {
        this.loading = false;
        this.isPlaying = true;
      });

      video.addEventListener('pause', () => {
        this.isPlaying = false;
      });

      video.addEventListener('waiting', () => {
        this.loading = true;
      });

      video.addEventListener('error', () => {
        this.lastError = 'Video error';
        this.loading = false;
        this.isPlaying = false;
      });
    },

    destroyPlayer() {
      if (this.hls) {
        this.hls.destroy();
        this.hls = null;
      }
      const video = this.$refs.videoEl;
      if (video) {
        video.removeAttribute('src');
        video.load();
      }
    },

    togglePlay() {
      const video = this.$refs.videoEl;
      if (!video || this.lastError) return;

      if (this.isPlaying) {
        video.pause();
      } else {
        video.play().catch(() => {
          this.isPlaying = false;
        });
      }
    },

    reloadStream() {
      this.initPlayer();
    },

    enterFullscreen() {
      const wrapper = this.$refs.wrapper;
      if (!wrapper) return;

      if (wrapper.requestFullscreen) wrapper.requestFullscreen();
      else if (wrapper.webkitRequestFullscreen)
        wrapper.webkitRequestFullscreen();
    },
  },
};
</script>

<style scoped>
.cam-player {
  display: flex;
  flex-direction: column;
  width: 100%;
  height: 100%;
  background: #020617;
  border-radius: 5px;
  border: 1px solid #1e293b;
  overflow: hidden;
}

.cam-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.4rem 0.75rem;
  background: #020617;
  border-bottom: 1px solid #1e293b;
  font-size: 0.8rem;
}

.cam-title {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.cam-name {
  font-weight: 600;
  color: #e5e7eb;
}

.cam-live {
  font-size: 0.7rem;
  padding: 0.1rem 0.35rem;
  border-radius: 999px;
  background: #dc2626;
  color: white;
}

.cam-status {
  display: flex;
  align-items: center;
  gap: 0.35rem;
  color: #9ca3af;
}

.cam-dot {
  width: 8px;
  height: 8px;
  border-radius: 999px;
}

.cam-dot.online {
  background: #22c55e;
}

.cam-dot.offline {
  background: #ef4444;
}

.cam-video-wrapper {
  position: relative;
  flex: 1;
  background: black;
  cursor: pointer;
}

.cam-video {
  width: 100%;
  height: 100%;
  object-fit: contain;
}

.cam-overlay-play {
  position: absolute;
  inset: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  color: rgba(255, 255, 255, 0.9);
  font-size: 3rem;
  text-shadow: 0 0 10px rgba(0, 0, 0, 0.8);
  pointer-events: none;
}

.cam-overlay-message {
  position: absolute;
  left: 0.75rem;
  bottom: 0.75rem;
  padding: 0.15rem 0.5rem;
  border-radius: 999px;
  background: rgba(15, 23, 42, 0.9);
  color: #e5e7eb;
  font-size: 0.75rem;
}

.cam-overlay-message.error {
  background: rgba(127, 29, 29, 0.9);
}

.cam-controls {
  display: flex;
  gap: 0.5rem;
  padding: 0.4rem 0.75rem 0.6rem;
  background: #020617;
  border-top: 1px solid #1e293b;
}

.cam-btn {
  padding: 0.25rem 0.7rem;
  font-size: 0.75rem;
  border-radius: 999px;
  border: 1px solid #1e293b;
  background: #020617;
  color: #e5e7eb;
  cursor: pointer;
  transition:
    background 0.15s ease,
    transform 0.1s ease,
    border-color 0.15s ease;
}

.cam-btn:hover {
  background: #0f172a;
  border-color: #334155;
}

.cam-btn:active {
  transform: scale(0.97);
}
</style>
