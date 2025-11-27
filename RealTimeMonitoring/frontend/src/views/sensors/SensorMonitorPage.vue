<template>
  <div class="content-wrapper">
    <div class="header">
      <h2>Sensors Monitoring</h2>
    </div>

    <div v-if="equipmentById" class="main-contain">
      <!-- Equipment Info -->
      <div class="equipment-info">
        <!-- Header -->
        <div class="info-header">
          <div class="topic">
            <h3>Equipment Information</h3>
            <el-popconfirm
              confirm-button-text="Yes"
              cancel-button-text="No"
              width="200"
              title="Are you sure to delete this equipment?"
              @confirm="handleDeleteEquipment"
            >
              <template #reference>
                <button v-if="isEquipmentEditing" class="delete-btn">
                  Delete
                </button>
              </template>
              <template #actions="{ confirm, cancel }">
                <el-button size="small" text @click="cancel">Cancel</el-button>
                <el-button
                  size="small"
                  color="var(--primary-color)"
                  @click="confirm"
                >
                  Yes
                </el-button>
              </template>
            </el-popconfirm>
          </div>
          <div class="actions">
            <template v-if="!isEquipmentEditing">
              <el-button
                color="var(--primary-color)"
                @click="openEquipmentEdit"
              >
                <div class="actions-btn">
                  <span class="material-symbols-rounded filled"
                    >edit_square</span
                  >
                  <span v-if="!isMobile">Edit</span>
                </div>
              </el-button>
            </template>

            <template v-else-if="isEquipmentEditing">
              <div class="actions-btn-group">
                <el-button
                  color="var(--primary-color)"
                  @click="handleEditEquipment"
                >
                  <div class="actions-btn">
                    <span class="material-symbols-rounded filled">save</span>
                    <span v-if="!isMobile">Save</span>
                  </div>
                </el-button>

                <el-button text @click="cancelEquipmentEdit">
                  <div class="actions-btn">
                    <span class="material-symbols-rounded filled">cancel</span>
                    <span v-if="!isMobile">Cancel</span>
                  </div>
                </el-button>
              </div>
            </template>
          </div>
        </div>
        <!-- Desktop -->
        <el-descriptions
          v-if="!isMobile"
          :column="2"
          border
          direction="horizontal"
          class="fixed-layout"
        >
          <el-descriptions-item label="Name">
            <div class="field-wrapper">
              <span v-show="!isEquipmentEditing">{{
                equipmentById.equipment_name
              }}</span>
              <el-input
                v-show="isEquipmentEditing"
                v-model="equipmentEditForm.equipment_name"
                size="small"
                placeholder="Equipment name"
                :class="{ 'is-error': equipmentEditFormNameError }"
                @blur="
                  equipmentEditFormNameError =
                    !equipmentEditForm.equipment_name.trim()
                "
                @change="
                  equipmentEditFormNameError =
                    !equipmentEditForm.equipment_name.trim()
                "
                @input="equipmentEditFormNameError = false"
              />
            </div>
          </el-descriptions-item>

          <el-descriptions-item label="Type">
            <el-tag
              color="#65737e"
              style="border-color: transparent; color: white"
            >
              {{ equipmentById.equipment_type }}
            </el-tag>
          </el-descriptions-item>

          <el-descriptions-item label="Room">
            <div class="field-wrapper">
              <span v-show="!isEquipmentEditing">
                {{ equipmentById.room }}, {{ equipmentById.floor }}
              </span>
              <el-select
                v-show="isEquipmentEditing"
                v-model="equipmentEditForm.room_id"
                size="small"
                placeholder="Select room"
              >
                <el-option
                  v-for="room in roomOptions"
                  :key="room.id"
                  :label="`${room.room_name}, ${room.floor}`"
                  :value="room.id"
                />
              </el-select>
            </div>
          </el-descriptions-item>

          <el-descriptions-item label="IP Address">
            {{ equipmentById.ip_address }}
          </el-descriptions-item>

          <el-descriptions-item label="Unit ID">
            {{ equipmentById.unit_id }}
          </el-descriptions-item>

          <el-descriptions-item label="Status">
            <div class="field-wrapper">
              <span v-show="!isEquipmentEditing">
                <el-tag
                  :type="equipmentById.status === 'Active' ? 'success' : 'info'"
                >
                  {{ equipmentById.status }}
                </el-tag>
              </span>
              <el-radio-group
                v-show="isEquipmentEditing"
                v-model="equipmentEditForm.status"
                size="small"
              >
                <el-radio-button label="Active" :value="0" />
                <el-radio-button label="Inactive" :value="1" />
              </el-radio-group>
            </div>
          </el-descriptions-item>

          <el-descriptions-item label="Last Updated">
            {{ formatDateTime(equipmentById.updated_at) }}
          </el-descriptions-item>
        </el-descriptions>
        <!-- Mobile -->
        <template v-else>
          <div class="card-wrapper">
            <!-- Type + Status -->
            <div style="display: flex; justify-content: space-between">
              <el-tag>
                {{ equipmentById.equipment_type }}
              </el-tag>

              <div class="field-wrapper">
                <div>
                  <span v-show="!isEquipmentEditing">
                    <el-tag
                      :type="
                        equipmentById.status === 'Active' ? 'success' : 'info'
                      "
                    >
                      {{ equipmentById.status }}
                    </el-tag>
                  </span>

                  <el-radio-group
                    v-show="isEquipmentEditing"
                    v-model="equipmentEditForm.status"
                    size="small"
                  >
                    <el-radio-button label="Active" :value="0" />
                    <el-radio-button label="Inactive" :value="1" />
                  </el-radio-group>
                </div>
              </div>
            </div>

            <!-- Name -->
            <div class="field-wrapper">
              <strong>Name:</strong>
              <div>
                <span v-show="!isEquipmentEditing">{{
                  equipmentById.equipment_name
                }}</span>
                <el-input
                  v-show="isEquipmentEditing"
                  v-model="equipmentEditForm.equipment_name"
                  size="small"
                  placeholder="Equipment name"
                  :class="{ 'is-error': equipmentEditFormNameError }"
                  @blur="
                    equipmentEditFormNameError =
                      !equipmentEditForm.equipment_name.trim()
                  "
                  @change="
                    equipmentEditFormNameError =
                      !equipmentEditForm.equipment_name.trim()
                  "
                  @input="equipmentEditFormNameError = false"
                />
              </div>
            </div>

            <!-- Room -->
            <div class="field-wrapper">
              <strong>Room:</strong>
              <div>
                <span v-show="!isEquipmentEditing">
                  {{ equipmentById.room }}, {{ equipmentById.floor }}
                </span>
                <el-select
                  v-show="isEquipmentEditing"
                  v-model="equipmentEditForm.room_id"
                  size="small"
                  placeholder="Select room"
                >
                  <el-option
                    v-for="room in roomOptions"
                    :key="room.id"
                    :label="`${room.room_name}, ${room.floor}`"
                    :value="room.id"
                  />
                </el-select>
              </div>
            </div>

            <!-- Fixed info -->
            <div class="field-wrapper">
              <strong>IP Address:</strong>
              <div>{{ equipmentById.ip_address }}</div>
            </div>

            <div class="field-wrapper">
              <strong>Unit ID:</strong>
              <div>{{ equipmentById.unit_id }}</div>
            </div>

            <div class="field-wrapper">
              <strong>Last Updated:</strong>
              <div>{{ formatDateTime(equipmentById.updated_at) }}</div>
            </div>
          </div>
        </template>
      </div>
      <!-- Sensor Info -->
      <div class="sensors-info">
        <div
          v-for="sensor in equipmentById.sensors"
          :key="sensor.id"
          :name="sensor.id"
          class="sensor-card"
        >
          <el-collapse v-model="activeSensorId">
            <el-collapse-item>
              <template #title>
                <div class="sensor-card-header">
                  <!-- Edit / Cancel Button -->
                  <el-button
                    :color="
                      isSensorEditingMap[sensor.id]
                        ? ''
                        : 'var(--primary-color)'
                    "
                    :text="isSensorEditingMap[sensor.id] ? true : false"
                    @click.stop="toggleSensorEdit(sensor.id, sensor)"
                  >
                    <span class="material-symbols-rounded filled">
                      {{
                        isSensorEditingMap[sensor.id] ? 'cancel' : 'edit_square'
                      }}
                    </span>
                  </el-button>

                  <!-- Sensor Name -->
                  <template v-if="!isSensorEditingMap[sensor.id]">
                    <h4>{{ sensor.sensor_name }}</h4>
                  </template>

                  <template v-else>
                    <el-input
                      v-model="sensorEditForms[sensor.id].sensor_name"
                      size="small"
                      placeholder="Sensor name"
                      :class="{
                        'is-error':
                          sensorEditFormErrors[sensor.id]?.sensor_name,
                      }"
                      @blur="validateSensorEditForm(sensor.id, 'sensor_name')"
                      @change="validateSensorEditForm(sensor.id, 'sensor_name')"
                      @input="
                        sensorEditFormErrors[sensor.id].sensor_name = false
                      "
                    />
                  </template>

                  <el-button
                    v-if="isSensorEditingMap[sensor.id]"
                    color="var(--primary-color)"
                    @click.stop="
                      handleEditSensor(sensor.id, sensorEditForms[sensor.id])
                    "
                  >
                    <span class="material-symbols-rounded filled">save</span>
                  </el-button>

                  <el-popconfirm
                    confirm-button-text="Yes"
                    cancel-button-text="No"
                    width="200"
                    title="Are you sure to delete this sensor?"
                    @confirm="handleDeleteSensor(sensor.id)"
                  >
                    <template #reference>
                      <button
                        v-if="isSensorEditingMap[sensor.id]"
                        class="delete-btn"
                        @click.stop
                      >
                        Delete
                      </button>
                    </template>
                    <template #actions="{ confirm, cancel }">
                      <el-button size="small" text @click="cancel"
                        >Cancel</el-button
                      >
                      <el-button
                        size="small"
                        color="var(--primary-color)"
                        @click="confirm"
                      >
                        Yes
                      </el-button>
                    </template>
                  </el-popconfirm>
                </div>
              </template>

              <template #default>
                <div class="sensor-content">
                  <!-- Edited Contents -->
                  <div class="edited-content">
                    <!-- Cam. -->
                    <template v-if="sensor.sensor_type === 'Cam.'">
                      <div class="input-content">
                        Username:
                        <el-input
                          v-if="!isSensorEditingMap[sensor.id]"
                          :model-value="sensor.config?.username"
                          disabled
                          placeholder="Username"
                        />
                        <el-input
                          v-else
                          v-model="sensorEditForms[sensor.id].config.username"
                          placeholder="Username"
                          :class="{
                            'is-error':
                              sensorEditFormErrors[sensor.id]?.username,
                          }"
                          @blur="validateSensorEditForm(sensor.id, 'username')"
                          @change="
                            validateSensorEditForm(sensor.id, 'username')
                          "
                          @input="
                            sensorEditFormErrors[sensor.id].username = false
                          "
                        />
                      </div>

                      <div class="input-content">
                        Password:
                        <el-input
                          v-if="!isSensorEditingMap[sensor.id]"
                          :model-value="sensor.config?.password"
                          type="password"
                          show-password
                          disabled
                          placeholder="Password"
                        />
                        <el-input
                          v-else
                          v-model="sensorEditForms[sensor.id].config.password"
                          placeholder="Password"
                          type="password"
                          show-password
                          :class="{
                            'is-error':
                              sensorEditFormErrors[sensor.id]?.password,
                          }"
                          @blur="validateSensorEditForm(sensor.id, 'password')"
                          @change="
                            validateSensorEditForm(sensor.id, 'password')
                          "
                          @input="
                            sensorEditFormErrors[sensor.id].password = false
                          "
                        />
                      </div>
                    </template>

                    <!-- Others Sensor -->
                    <template v-else>
                      <div
                        v-show="!(sensor.sensor_type === 'Power')"
                        class="input-content"
                      >
                        Lower Threshold:
                        <el-input
                          v-if="!isSensorEditingMap[sensor.id]"
                          :model-value="sensor.config?.lower_threshold"
                          disabled
                          placeholder="Lower threshold"
                        />
                        <el-input
                          v-else
                          v-model="
                            sensorEditForms[sensor.id].config.lower_threshold
                          "
                          placeholder="Lower threshold"
                          :class="{
                            'is-error':
                              sensorEditFormErrors[sensor.id]?.lower_threshold,
                          }"
                          @blur="
                            validateSensorEditForm(sensor.id, 'lower_threshold')
                          "
                          @change="
                            validateSensorEditForm(sensor.id, 'lower_threshold')
                          "
                          @input="
                            sensorEditFormErrors[sensor.id].lower_threshold =
                              false
                          "
                        />
                      </div>

                      <div
                        v-show="!(sensor.sensor_type === 'Power')"
                        class="input-content"
                      >
                        Upper Threshold:
                        <el-input
                          v-if="!isSensorEditingMap[sensor.id]"
                          :model-value="sensor.config?.upper_threshold"
                          disabled
                          placeholder="Upper threshold"
                        />
                        <el-input
                          v-else
                          v-model="
                            sensorEditForms[sensor.id].config.upper_threshold
                          "
                          placeholder="Upper threshold"
                          :class="{
                            'is-error':
                              sensorEditFormErrors[sensor.id]?.upper_threshold,
                          }"
                          @blur="
                            validateSensorEditForm(sensor.id, 'upper_threshold')
                          "
                          @change="
                            validateSensorEditForm(sensor.id, 'upper_threshold')
                          "
                          @input="
                            sensorEditFormErrors[sensor.id].upper_threshold =
                              false
                          "
                        />
                      </div>
                    </template>
                  </div>
                  <!-- Sensor Tags -->
                  <div class="tag-content">
                    <el-tag
                      size="small"
                      :color="getSensorTagColor(sensor.sensor_type)"
                      style="color: white; border-color: transparent"
                      >{{ sensor.sensor_type }}</el-tag
                    >
                    <el-tag v-if="sensor.sensor_type !== 'Cam.'" size="small">{{
                      `Register: ${sensor.register}`
                    }}</el-tag>
                    <el-tag v-if="sensor.sensor_type !== 'Cam.'" size="small">{{
                      `Func. Code: ${sensor.func_code}`
                    }}</el-tag>
                    <el-tag v-if="sensor.sensor_type !== 'Cam.'" size="small">{{
                      `Read Num.: ${sensor.read_num}`
                    }}</el-tag>
                  </div>
                </div>
              </template>
            </el-collapse-item>
          </el-collapse>
          <!-- Graph Monitoring -->
          <monitoring-chart :target-sensor="sensor" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { formatDateTime } from '../../utils/dateFormat';

import { mapState, mapActions } from 'pinia';
import { useUiStore } from '../../store/ui';
import { useSensorStore } from '../../store/sensor';

import {
  ElTag,
  ElButton,
  ElDescriptions,
  ElDescriptionsItem,
  ElInput,
  ElRadioGroup,
  ElRadioButton,
  ElSelect,
  ElOption,
  ElPopconfirm,
  ElCollapse,
  ElCollapseItem,
} from 'element-plus';

import MonitoringChart from '../../components/organisms/sensor/MonitoringChart.vue';

export default {
  name: 'SensorMonitorPage',
  components: {
    ElTag,
    ElButton,
    ElDescriptions,
    ElDescriptionsItem,
    ElInput,
    ElRadioGroup,
    ElRadioButton,
    ElSelect,
    ElOption,
    ElPopconfirm,
    ElCollapse,
    ElCollapseItem,
    MonitoringChart,
  },
  data() {
    return {
      isEquipmentEditing: false,
      equipmentEditForm: {
        equipment_name: '',
        room_id: null,
        status: null,
      },
      equipmentEditFormNameError: false,

      activeSensorId: null,
      isSensorEditingMap: {},
      sensorEditForms: {},
      sensorEditFormErrors: {},
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSensorStore, ['equipmentById', 'roomOptions']),
  },
  watch: {},
  async mounted() {
    await this.preloadSensorMonitorData(this.$route.params.id);
  },
  methods: {
    ...mapActions(useSensorStore, [
      'preloadSensorMonitorData',
      'updateEquipment',
      'deleteEquipment',
      'updateSensor',
      'deleteSensor',
    ]),
    formatDateTime,
    // Equipment
    openEquipmentEdit() {
      this.equipmentEditForm.equipment_name = this.equipmentById.equipment_name;
      this.equipmentEditForm.room_id = this.roomOptions.find(
        (room) =>
          room.room_name === this.equipmentById.room &&
          room.floor === this.equipmentById.floor,
      )?.id;
      this.equipmentEditForm.status =
        this.equipmentById.status === 'Active' ? 0 : 1;

      this.equipmentEditFormNameError = false;
      this.isEquipmentEditing = true;
    },
    cancelEquipmentEdit() {
      this.equipmentEditForm = {
        equipment_name: '',
        room_id: null,
        status: null,
      };

      this.equipmentEditFormNameError = false;
      this.isEquipmentEditing = false;
    },
    async handleEditEquipment() {
      if (!this.equipmentEditForm.equipment_name.trim()) {
        this.equipmentEditFormNameError = true;
        return;
      }
      await this.updateEquipment(this.$route.params.id, this.equipmentEditForm);
      this.isEquipmentEditing = false;
    },
    async handleDeleteEquipment() {
      if (await this.deleteEquipment(this.$route.params.id)) {
        this.$router.push({ name: 'sensors-manage' });
        this.isEquipmentEditing = false;
      }
    },
    // Sensor
    getSensorTagColor(sensorType) {
      switch (sensorType) {
        case 'Temp.':
          return '#d62d20';
        case 'Humid.':
          return '#0057e7';
        case 'Power':
          return '#ffa700';
        default:
          return '#008744';
      }
    },
    toggleSensorEdit(sensorId, sensor) {
      const isEditing = this.isSensorEditingMap[sensorId];

      if (!isEditing) {
        this.sensorEditForms[sensorId] = JSON.parse(JSON.stringify(sensor));
        this.sensorEditFormErrors[sensorId] = {
          sensor_name: false,
          username: false,
          password: false,
          lower_threshold: false,
          upper_threshold: false,
        };
      } else {
        delete this.sensorEditForms[sensorId];
        delete this.sensorEditFormErrors[sensorId];
      }

      this.isSensorEditingMap[sensorId] = !isEditing;
    },
    isNumberish(val) {
      if (val === '' || val === null || val === undefined) return false;
      const n = Number(val);
      return Number.isFinite(n);
    },
    validateSensorEditForm(sensorId, field) {
      const form = this.sensorEditForms[sensorId];
      if (!form) return;

      const errs = this.sensorEditFormErrors[sensorId] || {};

      switch (field) {
        case 'sensor_name':
          errs.sensor_name = !form.sensor_name?.trim();
          break;

        case 'username':
          errs.username = !form.config?.username?.trim();
          break;

        case 'password':
          errs.password = !form.config?.password?.trim();
          break;

        case 'lower_threshold': {
          const v = form.config?.lower_threshold;
          errs.lower_threshold = !this.isNumberish(v);
          break;
        }

        case 'upper_threshold': {
          const v = form.config?.upper_threshold;
          errs.upper_threshold = !this.isNumberish(v);
          break;
        }
      }
      this.sensorEditFormErrors[sensorId] = { ...errs };
    },
    async handleEditSensor(sensorId, sensorData) {
      const errs = this.sensorEditFormErrors[sensorId] || {};

      const hasAnyError = Object.values(errs).some(Boolean);
      if (hasAnyError) return;

      const payload = {
        sensor_name: sensorData.sensor_name?.trim(),
        config: { ...sensorData.config },
      };

      if (payload.config && 'lower_threshold' in payload.config) {
        payload.config.lower_threshold = Number(payload.config.lower_threshold);
      }
      if (payload.config && 'upper_threshold' in payload.config) {
        payload.config.upper_threshold = Number(payload.config.upper_threshold);
      }

      await this.updateSensor(this.$route.params.id, sensorId, payload);

      this.isSensorEditingMap[sensorId] = false;
      delete this.sensorEditForms[sensorId];
      delete this.sensorEditFormErrors[sensorId];
    },
    async handleDeleteSensor(sensorId) {
      if (await this.deleteSensor(this.$route.params.id, sensorId)) {
        this.isSensorEditingMap[sensorId] = false;
        delete this.sensorEditForms[sensorId];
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

.main-contain {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.equipment-info {
  background-color: white;
  border-radius: 5px;
  padding: 0.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.info-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0;
}

.topic {
  height: 100%;
  display: flex;
  align-items: center;
  gap: clamp(0.4rem, 2vw, 1rem);
}

.topic h3 {
  font-size: clamp(1rem, 2vw, 1.2rem);
  color: var(--primary-color);
  font-weight: 700;
  display: flex;
  align-items: center;
}

.delete-btn {
  color: #aaa;
  background: none;
  border: none;
  padding: 0;
  margin: 0;
  margin-right: 0.5rem;
  cursor: pointer;
}
.delete-btn:hover {
  color: var(--danger-color);
  text-decoration: underline;
}

:deep(.topic .el-button) {
  border-radius: 5px !important;
  aspect-ratio: 1 / 1;
  padding: 0 !important;
  width: clamp(2rem, 2vh, 5rem);
  height: clamp(2rem, 2vh, 5rem);
  align-items: center;
  justify-content: center;
}

.actions {
  display: flex;
  justify-content: flex-end;
  align-items: center;
  gap: 0.5rem;
  width: 100px;
  height: fit-content;
}

.actions:empty::after {
  content: '';
  display: block;
  width: 100px;
}

:deep(.actions .el-button) {
  border-radius: 5px !important;
  padding: clamp(0.8rem, 2vw, 1rem) clamp(0.4rem, 2vw, 0.5rem) !important;
}

:deep(.el-button.is-text:not(:first-child)) {
  margin: 0 !important;
}

.actions-btn-group {
  display: flex !important;
  align-items: center !important;
  gap: 0.5rem !important;
}

.actions-btn {
  display: flex !important;
  align-items: center !important;
  gap: 0.5rem !important;
}

.actions-btn span {
  font-size: 0.9rem;
  font-weight: 600;
}

.field-wrapper {
  position: relative;
  min-height: 28px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  min-height: 32px;
}

.field-wrapper strong {
  font-weight: 600;
  font-size: 0.9rem;
  color: var(--text-primary);
  white-space: nowrap;
}

:deep(.field-wrapper span .el-tag) {
  width: auto !important;
  display: inline-flex !important;
  align-items: center;
  justify-content: space-between;
  padding: 0 1.5rem;
}

:deep(.field-wrapper .el-tag) {
  height: 24px;
  font-size: 0.85rem;
  border-radius: 5px;
  height: 28px;
  line-height: 1;
}

:deep(.fixed-layout .el-descriptions__table) {
  table-layout: fixed;
}

:deep(.el-descriptions__table) {
  table-layout: fixed !important;
  width: 100% !important;
}

:deep(.el-descriptions__cell.is-bordered-label),
:deep(.el-descriptions__cell.is-bordered-content) {
  width: 50% !important;
}

:deep(.el-input.is-error .el-input__wrapper) {
  border-color: var(--danger-color) !important;
  box-shadow: 0 0 0 1px var(--danger-color) inset !important;
}

:deep(.el-radio-button__inner) {
  font-size: 0.8rem;
  padding: 2px 8px;
}

:deep(.el-input__inner),
:deep(.el-select__placeholder),
:deep(.el-select__selected-item) {
  font-size: 0.9rem;
}

:deep(.el-select) {
  width: 100% !important;
}

.field-wrapper > * {
  transition: opacity 0.25s ease;
}
.field-wrapper > [v-show='false'] {
  position: absolute;
  opacity: 0;
  pointer-events: none;
}

:deep(.el-descriptions__cell) {
  vertical-align: middle;
  padding: 6px 12px;
}

:deep(.el-descriptions__label) {
  width: 160px !important;
  min-width: 160px !important;
  font-weight: 600;
  white-space: nowrap;
}

.material-symbols-rounded.filled {
  font-variation-settings:
    'FILL' 1,
    'wght' 700,
    'GRAD' 0,
    'opsz' 24;
}

.card-wrapper {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.card-wrapper > div {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

@media (max-width: 768px) {
  .actions-btn-group {
    display: flex !important;
    flex-wrap: nowrap !important;
    align-items: center !important;
    justify-content: flex-end !important;
    gap: 0.75rem !important;
  }

  .actions-btn-group .el-button {
    min-width: 36px !important;
    padding: 0.4rem 0.6rem !important;
  }

  .topic .el-button {
    margin-right: 0.5rem !important;
  }

  .actions .el-button {
    margin-left: 0.4rem !important;
  }

  .info-header {
    align-items: flex-start !important;
  }

  .topic {
    flex: 1;
  }

  .delete-btn {
    padding: 0.1rem 0 0 0;
  }

  :deep(.field-wrapper .el-select__wrapper),
  :deep(.field-wrapper .el-input__wrapper) {
    min-width: 50vw;
  }
}

/* Sensors Info */
.sensors-info {
  background-color: var(--quinary-color);
  border-radius: 5px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
  padding: 0.5rem;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  min-height: 300px;
}

.sensor-card {
  background-color: white;
  border-radius: 5px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
  padding: 0.5rem;
  display: flex;
  flex-direction: column;
  justify-content: center;
  gap: 0.5rem;
}

:deep(.el-collapse-item__content) {
  padding: 0 !important;
  background: transparent !important;
}

.sensor-card-header {
  display: flex;
  align-items: center;
  width: 50%;
  min-height: 48px;
  gap: 0.5rem;
}
:deep(.sensor-card-header .el-button) {
  aspect-ratio: 1/1;
  width: 2rem;
  height: 2rem;
}
:deep(.sensor-card-header .el-button span) {
  font-size: 0.9rem;
}
:deep(.sensor-card-header .el-input__wrapper) {
  height: 24px;
}

.sensor-content {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 100%;
  width: 100%;
  padding: 0 0.5rem 0.5rem 0.5rem;
  gap: 0.5rem;
}

.edited-content {
  display: flex;
  align-items: center;
  width: 350px;
  gap: 0.5rem;
}

:deep(.input-content .el-input__wrapper) {
  height: 24px;
}

.tag-content {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  flex-wrap: wrap;
  gap: 0.5rem;
}

@media (max-width: 768px) {
  .sensor-card-header {
    width: 80%;
  }

  .sensor-card-header > div:nth-child(1) {
    width: 100%;
    gap: 0.8rem;
  }

  .sensor-card-header > div:nth-child(2) {
    gap: 0.5rem;
  }

  .sensor-card-header > div:nth-child(2) .el-tag {
    font-size: 0.7rem;
    padding: 0.2rem;
  }

  .edited-content {
    flex-wrap: wrap;
    width: 175px;
  }
}
</style>
