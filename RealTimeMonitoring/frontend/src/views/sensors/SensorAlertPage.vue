<template>
  <div class="content-wrapper">
    <div class="header">
      <h2>Alert Management</h2>
      <div>
        <el-button
          v-if="isEditing"
          class="header-btn"
          type="info"
          @click="handleCancel"
        >
          <div class="header-btn-content">
            <span class="material-symbols-rounded"> cancel </span>
            <span v-if="!isMobile">Cancel</span>
          </div>
        </el-button>

        <el-button
          class="header-btn"
          color="var(--primary-color)"
          @click="
            () => {
              if (isEditing) {
                saveChanges();
              }
              isEditing = !isEditing;
            }
          "
        >
          <div class="header-btn-content">
            <span class="material-symbols-rounded">
              {{ isEditing ? 'save' : 'edit' }}
            </span>
            <span v-if="!isMobile">{{ isEditing ? 'Save' : 'Edit' }}</span>
          </div>
        </el-button>
      </div>
    </div>

    <div class="main-contain">
      <!-- ===== DESKTOP TABLE ===== -->
      <el-table v-if="!isMobile" :data="users" border>
        <el-table-column prop="username" label="Username" width="400" />

        <el-table-column label="Name" width="400">
          <template #default="scope">
            {{ scope.row.name }}
          </template>
        </el-table-column>

        <el-table-column label="Sensor Alert">
          <template #default="scope">
            <el-select
              v-model="scope.row.sensorTypes"
              :disabled="!isEditing"
              multiple
              placeholder="Select sensors"
            >
              <el-option
                v-for="type in sensorTypeOptions.filter(
                  (t) => t.type_name !== 'Cam.' && t.type_name !== 'Power',
                )"
                :key="type.id"
                :label="type.type_name"
                :value="type.id"
              />
            </el-select>
          </template>
        </el-table-column>
      </el-table>

      <!-- ===== MOBILE CARD MODE ===== -->
      <div v-else class="mobile-list">
        <div v-for="user in users" :key="user.id" class="mobile-card">
          <div class="mobile-card-header">
            <div class="mobile-username">{{ user.username }}</div>
            <div class="mobile-name">{{ user.name }}</div>
          </div>

          <div class="mobile-select">
            <label>Sensor Alert</label>
            <el-select
              v-model="user.sensorTypes"
              :disabled="!isEditing"
              multiple
              placeholder="Select sensors"
            >
              <el-option
                v-for="type in sensorTypeOptions.filter(
                  (t) => t.type_name !== 'Cam.' && t.type_name !== 'Power',
                )"
                :key="type.id"
                :label="type.type_name"
                :value="type.id"
              />
            </el-select>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'pinia';
import api from '../../api/axios';
import { useUiStore } from '../../store/ui';
import { useSensorStore } from '../../store/sensor';

import {
  ElTable,
  ElTableColumn,
  ElSelect,
  ElOption,
  ElButton,
} from 'element-plus';
import { mapActions } from 'pinia';

export default {
  name: 'SensorAlertPage',
  components: {
    ElTable,
    ElTableColumn,
    ElSelect,
    ElOption,
    ElButton,
  },

  data() {
    return {
      originalUsers: [],
      users: [],
      isEditing: false,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSensorStore, ['sensorTypeOptions']),
  },
  async mounted() {
    await this.preloadSensorAlertData();
    await this.loadUsers();
  },
  methods: {
    ...mapActions(useSensorStore, ['preloadSensorAlertData']),
    async loadUsers() {
      try {
        const res = await api.get('/api/sensors/alerts');
        this.users = res.data.data || [];

        this.users.forEach((u) => {
          if (!u.sensorTypes) u.sensorTypes = [];
        });
      } catch (err) {
        console.error('Failed to load users alert', err);
      } finally {
        this.originalUsers = JSON.parse(JSON.stringify(this.users));
      }
    },
    handleCancel() {
      // rollback ข้อมูลกลับไปเป็นของเดิม
      this.users = JSON.parse(JSON.stringify(this.originalUsers));
      this.isEditing = false;
    },
    async saveChanges() {
      try {
        const payload = this.users.map((u) => ({
          userId: u.id,
          sensorTypes: u.sensorTypes,
        }));

        const res = await api.post('/api/sensors/alerts', payload);

        if (res.data.success) {
          this.$message.success('Saved successfully');

          // reload + reset snapshot
          await this.loadUsers();

          this.isEditing = false;
        } else {
          this.$message.error(res.data.message || 'Save failed');
        }
      } catch (err) {
        console.error(err);
        this.$message.error('Something went wrong');
      }
    },
  },
};
</script>

<style scoped>
.content-wrapper {
  display: flex;
  flex-direction: column;
}

.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem 0.5rem 0 0.5rem;
  margin-bottom: clamp(0.1rem, 1vw, 0.5rem);
}

.header h2 {
  color: var(--primary-color);
  font-size: clamp(1.4rem, 2vw, 1.8rem);
}

.reset-btn {
  color: #aaa;
  background: none;
  border: none;
  margin: 0 0.5rem;
  cursor: pointer;
}
.reset-btn:hover {
  color: var(--danger-color);
  text-decoration: underline;
}

.header-btn {
  border-radius: 5px !important;
  padding: clamp(1.2rem, 2vw, 1.4rem) clamp(0.7rem, 1vw, 0.8rem) !important;
}

.header-btn-content {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.header-btn .material-symbols-rounded {
  font-variation-settings:
    'FILL' 0,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
  font-size: 1.5rem;
  color: var(--septenary-color);
}

.header-btn .material-symbols-rounded.isFilled {
  font-variation-settings:
    'FILL' 1,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
}

.header-btn span {
  font-size: 1rem;
  font-weight: 600;
}

.main-contain {
  display: flex;
  width: 100%;
  flex-direction: column;
}

/* ===== Mobile layout ===== */
.mobile-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.mobile-card {
  background: #ffffff;
  border-radius: 5px;
  padding: 0.75rem;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.08);
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.mobile-card-header {
  display: flex;
  flex-direction: column;
  gap: 0.2rem;
}

.mobile-username {
  font-weight: 700;
  color: var(--primary-color);
  font-size: 1rem;
}

.mobile-name {
  font-size: 0.9rem;
  color: #666;
}

.mobile-select {
  display: flex;
  flex-direction: column;
  gap: 0.3rem;
}

.mobile-select label {
  font-size: 0.85rem;
  font-weight: 600;
  color: #666;
}
</style>
