<template>
  <div class="settings-page">
    <!-- ===============================
         Auto Report Settings
    ================================ -->
    <div class="section">
      <h2 class="section-title">Auto Report Settings</h2>
      <p class="section-subtitle">Manage auto report for admin.</p>

      <div class="form-row">
        <div class="form-group">
          <label>Select Report</label>
          <el-select
            v-model="form.report"
            placeholder="Select Report"
            size="large"
            @change="onReportChange"
          >
            <el-option
              v-for="r in autoReportOptions.reports"
              :key="r.id"
              :label="r.reportName"
              :value="r.id"
            />
          </el-select>
        </div>

        <div class="form-group">
          <label>Schedule</label>
          <el-select
            v-model="form.schedule"
            placeholder="Select Schedule"
            size="large"
            :disabled="!canSelectSchedule"
            @change="onScheduleChange"
          >
            <el-option label="Daily" :value="1" />
            <el-option label="Weekly" :value="7" />
            <el-option label="Monthly" :value="30" />
          </el-select>
        </div>

        <div class="form-group">
          <label>Receiver</label>
          <el-select
            v-model="form.receivers"
            multiple
            collapse-tags
            filterable
            placeholder="Select Receiver"
            size="large"
            :disabled="!canSelectReceiver"
            @change="onReceiverChange"
          >
            <el-option
              v-for="u in adminUsers"
              :key="u.id"
              :label="u.displayName"
              :value="u.id"
            />
          </el-select>
        </div>
      </div>
    </div>

    <el-divider />

    <!-- ===============================
         Data Gathering Settings
    ================================ -->
    <div class="section">
      <div class="section-header">
        <div>
          <h2 class="section-title">Data Gathering Settings</h2>
          <p class="section-subtitle">Manage sensor data fetching frequency.</p>
        </div>
        <el-button class="edit-btn" circle @click="toggleDataGatheringEdit">
          <span class="material-symbols-rounded">
            {{ isEditDataGathering ? 'check_circle' : 'settings' }}
          </span>
        </el-button>
      </div>

      <div class="form-row">
        <div class="form-group">
          <label>Set Fetching Frequency</label>
          <el-select
            v-model="form.fetchingFrequency"
            placeholder="Select Frequency"
            size="large"
            :disabled="!isEditDataGathering"
          >
            <el-option label="1 min" value="1" />
            <el-option label="5 mins" value="5" />
            <el-option label="15 mins" value="15" />
            <el-option label="30 mins" value="30" />
            <el-option label="45 mins" value="45" />
            <el-option label="1 hour" value="60" />
          </el-select>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import api from '../../api/axios';
import { ElSelect, ElOption, ElButton, ElMessage } from 'element-plus';

export default {
  name: 'SettingsGeneralPage',
  components: {
    ElSelect,
    ElOption,
    ElButton,
  },
  data() {
    return {
      isEditDataGathering: false,

      autoReportOptions: {
        reports: [],
        adminReceivers: [],
      },
      saveReceiverDebounced: null,

      form: {
        report: null,
        schedule: null,
        receivers: [],
        fetchingFrequency: null,
      },
    };
  },

  computed: {
    canSelectSchedule() {
      return !!this.form.report;
    },
    canSelectReceiver() {
      return !!this.form.report && !!this.form.schedule;
    },
    adminUsers() {
      return this.autoReportOptions.adminReceivers || [];
    },
  },
  async mounted() {
    await Promise.all([
      this.fetchAutoReportOptions(),
      this.fetchFetchingInterval(),
    ]);
    this.saveReceiverDebounced = this.debounce(
      this.saveAutoReportSettings,
      600,
    );
  },

  methods: {
    async fetchAutoReportOptions() {
      const res = await api.get('api/Settings/auto-report/options');
      this.autoReportOptions = res.data.data;
    },
    onReportChange() {
      this.form.schedule = null;
      this.form.receivers = [];
    },
    async onScheduleChange() {
      this.form.receivers = [];

      if (!this.form.report || !this.form.schedule) return;

      try {
        const res = await api.get('api/Settings/auto-report', {
          params: {
            reportId: this.form.report,
            schedule: this.form.schedule,
          },
        });
        const data = res.data.data;

        if (!data) return;

        const isMatch =
          data.reportTemplateId === this.form.report &&
          data.schedule === this.form.schedule;

        if (!isMatch) return;

        await this.waitUntilAdminLoaded();

        this.form.receivers = [];
        await this.$nextTick();

        this.form.receivers = [...data.receiverIds];
        console.log('ADMIN USERS:', this.adminUsers);
        console.log('API DATA:', data);
        console.log('FORM SCHEDULE:', this.form.schedule);
      } catch (err) {
        console.warn('No auto-report config yet', err);
      }
    },
    async waitUntilAdminLoaded() {
      let retry = 0;

      while ((!this.adminUsers || this.adminUsers.length === 0) && retry < 10) {
        await new Promise((r) => setTimeout(r, 100));
        retry++;
      }
    },
    onReceiverChange() {
      if (
        !this.form.report ||
        !this.form.schedule ||
        this.form.receivers.length === 0
      ) {
        return;
      }

      this.saveReceiverDebounced();
    },
    async saveAutoReportSettings() {
      try {
        const payload = {
          report_id: this.form.report,
          schedule: this.form.schedule, // 1 | 7 | 30
          receiver_ids: this.form.receivers, // Guid[]
        };

        await api.post('api/Settings/auto-report', payload);

        ElMessage.success('Auto report updated');
      } catch (err) {
        console.error(err);
        ElMessage.error('Failed to auto save report settings');
      }
    },
    debounce(fn, delay = 500) {
      let timer;
      return function (...args) {
        clearTimeout(timer);
        timer = setTimeout(() => {
          fn.apply(this, args);
        }, delay);
      };
    },
    async fetchFetchingInterval() {
      const res = await api.get('api/Settings/fetching-interval');
      const data = res.data.data;
      if (data) {
        this.form.fetchingFrequency = String(data.interval);
      }
    },
    toggleDataGatheringEdit() {
      if (this.isEditDataGathering) {
        this.saveFetchingInterval();
      }

      this.isEditDataGathering = !this.isEditDataGathering;
    },
    async saveFetchingInterval() {
      try {
        await api.put('api/Settings/fetching-interval', {
          interval: Number(this.form.fetchingFrequency),
        });

        ElMessage.success('Fetching interval updated');
      } catch (err) {
        ElMessage.error('Failed to update fetching interval', err);
      }
    },
  },
};
</script>

<style scoped>
.settings-page {
  background: var(--septenary-color);
  min-height: 100%;
  padding: 24px 32px;
}

/* ===============================
   Section
=============================== */
.section {
  margin-bottom: 24px;
}

.section-title {
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--primary-color);
  margin-bottom: 4px;
}

.section-subtitle {
  font-size: 0.95rem;
  color: #64748b;
  margin-bottom: 16px;
}

.section-header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 12px;
  margin-bottom: 12px;
}

.edit-btn {
  border: 1px solid #cbd5f5;
  color: var(--primary-color);
  transition: all 0.2s ease;
}

.edit-btn:hover {
  border-color: var(--primary-color);
}

/* ===============================
   Auto Report Layout (Desktop)
=============================== */
.form-row {
  width: 100%;
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
  align-items: flex-end;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
  width: 100%;
}

.form-group label {
  font-size: 0.9rem;
  font-weight: 600;
  color: #0f172a;
}

.form-group :deep(.el-select) {
  width: 100%;
}

/* ===============================
   Tablet (≤ 1024px)
   → 2 ช่อง / แถว
=============================== */
@media (max-width: 1024px) {
  .form-row {
    grid-template-columns: repeat(2, 1fr);
  }
}

/* ===============================
   Mobile (≤ 640px)
   → เรียงแนวตั้งตามรูป
=============================== */
@media (max-width: 640px) {
  .settings-page {
    padding: 16px;
  }

  .form-row {
    grid-template-columns: 1fr;
    gap: 16px;
  }

  .section-title {
    font-size: 1.3rem;
  }

  .section-subtitle {
    font-size: 0.85rem;
  }
}
</style>
