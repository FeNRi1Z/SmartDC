<template>
  <div class="content-wrapper">
    <!-- HEADER -->
    <div class="header">
      <h2>Custom Report</h2>

      <div style="display: flex; gap: 0.75rem">
        <!-- Generate -->
        <div>
          <el-button
            class="header-btn"
            color="var(--primary-color)"
            @click="handleGenerateReport"
          >
            <div class="header-btn-content">
              <span class="material-symbols-rounded"> file_save </span>
              <span v-if="!isMobile">Generate Report</span>
            </div>
          </el-button>
        </div>

        <BaseModal
          :visible="isGeneratePdf"
          title="Generate Report"
          :width="'40%'"
          :align-center="!isMobile"
          :close-on-click-modal="true"
          :close-on-press-e-s-c="true"
          @update:visible="isGeneratePdf = $event"
          @confirm="generateReportByRange"
        >
          <el-form
            ref="generateReportForm"
            :model="generateReportForm"
            :rules="generateReportRules"
            label-position="top"
            :scroll-to-error="true"
            class="modal-content-wrapper"
          >
            <el-form-item label="Report File Name" prop="ReportFileName">
              <el-input
                v-model="generateReportForm.reportFileName"
                placeholder="Custom Your Report File Name"
                clearable
              />
            </el-form-item>

            <el-form-item
              v-if="!isMobile"
              label="Select Information Range"
              prop="dateTimeRange"
            >
              <el-date-picker
                v-model="generateReportForm.dateTimeRange"
                type="datetimerange"
                range-separator="To"
                start-placeholder="Start Date & Time"
                end-placeholder="End Date & Time"
                format="YYYY-MM-DD HH:mm"
                value-format="YYYY-MM-DDTHH:mm:ss"
                :shortcuts="dateTimeShortcuts"
                style="width: 100%"
                :teleported="false"
              />
            </el-form-item>

            <el-form-item
              v-else
              label="Select Information Range"
              prop="dateTimeRangeMobile"
            >
              <!-- Mobile -->
              <div class="mobile-picker-block">
                <div style="width: 100%; display: flex; gap: 0.5rem">
                  <el-date-picker
                    v-model="mobileDateTime.startDate"
                    type="date"
                    placeholder="Start Date"
                    value-format="YYYY-MM-DD"
                    size="small"
                    style="width: 50%"
                  />
                  <el-time-picker
                    v-model="mobileDateTime.startTime"
                    arrow-control
                    placeholder="Start time"
                    value-format="THH:mm:ss"
                    :default-value="new Date(2025, 9, 10, 0, 0)"
                    size="small"
                    style="width: 50%"
                  />
                </div>
                <div style="width: 100%; display: flex; gap: 0.5rem">
                  <el-date-picker
                    v-model="mobileDateTime.endDate"
                    type="date"
                    placeholder="End Date"
                    value-format="YYYY-MM-DD"
                    size="small"
                    style="width: 50%"
                  />
                  <el-time-picker
                    v-model="mobileDateTime.endTime"
                    arrow-control
                    placeholder="End time"
                    value-format="THH:mm:ss"
                    :default-value="new Date(2025, 9, 10, 0, 0)"
                    size="small"
                    style="width: 50%"
                  />
                </div>
              </div>
            </el-form-item>
          </el-form>

          <template #footer>
            <el-button text @click="isGeneratePdf = false">Close</el-button>
            <el-button
              color="var(--primary-color)"
              @click="generateReportByRange"
              >Generate</el-button
            >
          </template>
        </BaseModal>

        <!-- Edit / Save -->
        <div v-if="!isMobile">
          <el-button
            v-if="isEditing"
            class="header-btn"
            type="info"
            @click="handleCancel"
          >
            <div class="header-btn-content">
              <span class="material-symbols-rounded">cancel</span>
              <span v-if="!isMobile">Cancel</span>
            </div>
          </el-button>

          <el-button
            class="header-btn"
            color="var(--primary-color)"
            @click="
              () => {
                if (isEditing) handleSaveReport();
                else startEditing();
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
    </div>
  </div>

  <!-- META BLOCK -->
  <div class="main-contain">
    <div class="report-meta">
      <div style="display: flex; gap: 1.5rem">
        <h4 v-if="!isEditing" style="align-content: center">
          Report: {{ displayTemplate.report_name }}
        </h4>

        <h4 v-else style="display: flex; align-items: center; gap: 0.5rem">
          Report:
          <el-input
            v-model="displayTemplate.report_name"
            style="width: 300px; align-content: center"
            placeholder="Report name"
          />
        </h4>

        <el-popconfirm
          v-if="isEditing"
          confirm-button-text="Yes"
          cancel-button-text="No"
          width="300"
          title="Are you sure to delete this report?"
          @confirm="handleDeleteReport"
        >
          <template #reference>
            <button class="delete-btn">Delete</button>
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
    </div>
  </div>

  <!-- ================== 70/30 EDITOR ================== -->
  <div
    class="editor-container"
    :class="{
      'full-width-mode': !isEditing || isMobile,
      'edit-mode': isEditing && !isMobile,
    }"
  >
    <!-- Left Canvas -->
    <div class="canvas-section" :class="{ full: !isEditing || isMobile }">
      <div class="canvas-wrapper" :style="mobileStyle">
        <div
          class="page-a4"
          :class="{ 'mobile-zoom': isMobile }"
          @mousedown="isEditing && unselectAll()"
        >
          <!-- Alignment guides -->
          <div v-if="showVCenterGuide" class="align-guide vertical"></div>
          <div v-if="showHCenterGuide" class="align-guide horizontal"></div>

          <!-- Elements -->
          <ElementComponent
            v-for="el in elements"
            :key="el.id"
            :element="el"
            :all-elements="elements"
            :selected-id="selectedId"
            :is-editing="isEditing"
            @update-element="onElementUpdated"
            @moving="onElementMoving"
            @delete-element="onElementDeleted"
            @select="onElementSelect"
          />
        </div>
      </div>
    </div>

    <!-- Right Sidebar -->
    <div v-if="isEditing && !isMobile" class="element-sidebar">
      <h3 style="display: flex; justify-content: center">Report Elements</h3>
      <div class="element-item" @click="addText">Text Box</div>
      <div class="element-item" @click="addInformationRange">
        Information Range
      </div>
      <div class="element-item" @click="addAvgSensorValue">
        Average Sensor Value
      </div>
      <div class="element-item" @click="addMinMaxSensorValue">
        Min–Max Sensor Value Chart
      </div>
      <div class="element-item" @click="addEventSummary">
        Sensor Event Summary
      </div>
    </div>
  </div>
</template>

<script>
import { useUiStore } from '../../store/ui';
import { useReportStore } from '../../store/report';
import { mapState, mapActions } from 'pinia';

import {
  ElButton,
  ElPopconfirm,
  ElInput,
  ElDatePicker,
  ElTimePicker,
  ElForm,
  ElFormItem,
} from 'element-plus';

import BaseModal from '../../components/molecules/BaseModal.vue';
import ElementComponent from '../../components/organisms/report/ElementComponent.vue';

const PAGE_WIDTH = 794;
const PAGE_HEIGHT = 1123;
const GRID_SIZE = 15;
const MARGIN = 10;

export default {
  name: 'ReportPage',
  components: {
    ElButton,
    ElPopconfirm,
    ElInput,
    ElDatePicker,
    ElTimePicker,
    ElForm,
    ElFormItem,
    BaseModal,
    ElementComponent,
  },
  data() {
    return {
      isEditing: false,
      displayTemplate: { report_name: '' },

      elements: [],
      selectedId: null,
      originalElements: [],
      originalReportName: '',

      showVCenterGuide: false,
      showHCenterGuide: false,

      isGeneratePdf: false,
      generateReportForm: {
        reportFileName: '',
        dateTimeRange: null,
      },
      mobileDateTime: {
        startDate: null,
        startTime: null,
        endDate: null,
        endTime: null,
      },
      generateReportRules: {
        dateTimeRange: [
          {
            required: true,
            message: 'Please select the information range!',
            trigger: ['blur', 'change'],
          },
        ],
        dateTimeRangeMobile: [
          {
            validator: (rule, value, callback) => {
              const { startDate, startTime, endDate, endTime } =
                this.mobileDateTime;

              // 1) เช็คว่าครบทั้ง 4 ช่อง
              if (!startDate || !startTime || !endDate || !endTime) {
                return callback(
                  new Error('Please select the information range!'),
                );
              }

              // 2) รวมเป็น string YYYY-MM-DDTHH:mm:ss
              const start = `${startDate}${startTime}`;
              const end = `${endDate}${endTime}`;

              const validFormat = /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}$/;

              if (!validFormat.test(start) || !validFormat.test(end)) {
                return callback(new Error('Invalid datetime format'));
              }

              // 3) เช็คว่า start < end
              // ❗ใช้ new Date() แค่เทียบ ไม่ส่งไป backend
              const startD = new Date(start);
              const endD = new Date(end);

              if (startD >= endD) {
                return callback(new Error('Start must be earlier than end'));
              }

              callback(); // valid!
            },
            trigger: ['change', 'blur'],
          },
        ],
      },
      dateTimeShortcuts: [
        {
          text: 'Last hour',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setHours(start.getHours() - 1);
            return [start, end];
          },
        },
        {
          text: 'Last day',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 1);
            return [start, end];
          },
        },
        {
          text: 'Last week',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setDate(start.getDate() - 7);
            return [start, end];
          },
        },
        {
          text: 'Last month',
          value: () => {
            const end = new Date();
            const start = new Date();
            start.setMonth(start.getMonth() - 1);
            return [start, end];
          },
        },
      ],
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useReportStore, ['template']),
    mobileStyle() {
      return {
        '--mobile-scale': this.isMobile ? 0.485 : 1,
      };
    },
  },
  watch: {
    async '$route.params.id'(newId) {
      if (!newId) return;
      const data = await this.loadTemplate(newId);
      this.displayTemplate = data ? { ...data } : { report_name: '' };
      this.elements = data.layout_json?.elements || [];
    },
    isMobile(newVal) {
      if (newVal) this.isEditing = false;
    },
  },
  async mounted() {
    const id = this.$route.params.id;

    try {
      const data = await this.loadTemplate(id);
      this.displayTemplate = { ...data };
      this.elements = data.layout_json?.elements || [];
    } catch (err) {
      console.warn('Template missing → creating new …', err);

      const newOne = await this.createTemplate();
      await this.loadReports();
      this.$router.replace(`/report/${newOne.id}`);
    }
  },
  methods: {
    ...mapActions(useUiStore, ['loadReports']),
    ...mapActions(useReportStore, [
      'createTemplate',
      'loadTemplate',
      'updateTemplate',
      'deleteReport',
      'generatePdf',
    ]),
    onElementSelect(id) {
      this.selectedId = id;
    },
    unselectAll() {
      this.selectedId = null;
    },
    onElementUpdated(updated) {
      const idx = this.elements.findIndex((e) => e.id === updated.id);
      if (idx !== -1) this.elements[idx] = { ...updated };
    },
    onElementMoving(rect) {
      if (rect.done) {
        this.showVCenterGuide = false;
        this.showHCenterGuide = false;
        return;
      }

      const cx = rect.x + rect.width / 2;
      const cy = rect.y + rect.height / 2;

      this.showVCenterGuide = Math.abs(cx - PAGE_WIDTH / 2) <= GRID_SIZE;
      this.showHCenterGuide = Math.abs(cy - PAGE_HEIGHT / 2) <= GRID_SIZE;
    },
    onElementDeleted(id) {
      this.elements = this.elements.filter((e) => e.id !== id);
      if (this.selectedId === id) this.selectedId = null;
    },
    startEditing() {
      this.originalElements = JSON.parse(JSON.stringify(this.elements));
      this.originalReportName = this.displayTemplate.report_name;
    },
    handleCancel() {
      this.elements = JSON.parse(JSON.stringify(this.originalElements));
      this.displayTemplate.report_name = this.originalReportName;

      this.selectedId = null;
      this.isEditing = false;
    },
    async handleSaveReport() {
      this.selectedId = null;
      const payload = {
        report_name: this.displayTemplate.report_name,
        layout_json: {
          elements: this.elements,
        },
      };
      // save to backend
      await this.updateTemplate(this.$route.params.id, payload);
      // load latest from backend
      const fresh = await this.loadTemplate(this.$route.params.id);
      // Get store instance
      const reportStore = useReportStore();
      // patch template
      reportStore.$patch({
        template: fresh,
      });

      await this.loadReports();
      this.isEditing = false;
    },
    async handleDeleteReport() {
      const ok = await this.deleteReport(this.$route.params.id);
      if (ok) {
        await this.loadReports();
        this.$router.push('/report');
      }
    },
    async handleGenerateReport() {
      this.isGeneratePdf = true;
      this.$nextTick(() => {
        if (this.$refs.generateReportForm) {
          this.$refs.generateReportForm.resetFields();
        }
      });
    },
    combineMobileDateTime() {
      const { startDate, startTime, endDate, endTime } = this.mobileDateTime;

      if (!startDate || !startTime || !endDate || !endTime) {
        return null; // incomplete
      }

      const start = `${startDate}${startTime}`; // string concat
      const end = `${endDate}${endTime}`;

      // Validate structure manually
      const validFormat = /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}$/;

      if (!validFormat.test(start) || !validFormat.test(end)) {
        console.error('Invalid mobile datetime format:', { start, end });
        return null;
      }

      return {
        start: start, // no UTC conversion
        end: end, // plain ISO local
      };
    },
    async generateReportByRange() {
      console.log('Start Generate.');
      this.$refs.generateReportForm.validate(async (valid) => {
        if (!valid) return;

        let infoRange = null;

        if (this.isMobile) {
          infoRange = this.combineMobileDateTime();
        } else {
          infoRange = {
            start: this.generateReportForm.dateTimeRange[0],
            end: this.generateReportForm.dateTimeRange[1],
          };
        }

        const fileName =
          this.generateReportForm.reportFileName || this.template.report_name;

        const ok = await this.generatePdf(
          this.$route.params.id,
          infoRange,
          fileName,
        );

        if (ok) {
          console.log('PDF Downloaded');
        }
      });
    },
    // ======================== Elements ========================
    findFreeSpot() {
      let x = MARGIN;
      let y = MARGIN;
      const step = 40;
      const W = 200;
      const H = 50;

      while (true) {
        let overlap = this.elements.some((el) => {
          const separated =
            x + W <= el.x ||
            x >= el.x + el.width ||
            y + H <= el.y ||
            y >= el.y + el.height;

          return !separated;
        });

        if (!overlap) break;

        x += step;
        if (x + W > PAGE_WIDTH - MARGIN) {
          x = MARGIN;
          y += step;
        }
        if (y + H > PAGE_HEIGHT - MARGIN) break;
      }

      x = Math.round(x / GRID_SIZE) * GRID_SIZE;
      y = Math.round(y / GRID_SIZE) * GRID_SIZE;
      return { x, y };
    },
    addText() {
      const pos = this.findFreeSpot();
      this.elements.push({
        id: crypto.randomUUID(),
        type: 'text',
        x: pos.x,
        y: pos.y,
        width: 300,
        height: 100,
        config: {
          html: '<p>Text...</p>',
          fontSize: 14,
          align: 'left',
        },
      });
    },
    addInformationRange() {
      const pos = this.findFreeSpot();
      this.elements.push({
        id: crypto.randomUUID(),
        type: 'information-range',
        x: pos.x,
        y: pos.y,
        width: 300,
        height: 100,
        config: {
          html: '<p>Text...</p>',
          fontSize: 14,
          align: 'center',
        },
      });
    },
    addAvgSensorValue() {
      const pos = this.findFreeSpot();
      this.elements.push({
        id: crypto.randomUUID(),
        type: 'avg-sensor',
        x: pos.x,
        y: pos.y,
        width: 230,
        height: 100,
        config: {
          sensorTypes: ['Temp.'],
          decimals: 2,
          showUnit: true,
        },
      });
    },
    addMinMaxSensorValue() {
      const pos = this.findFreeSpot();
      this.elements.push({
        id: crypto.randomUUID(),
        type: 'minmax-sensor',
        x: pos.x,
        y: pos.y,
        width: 260,
        height: 130,
        config: {
          sensorTypes: ['Temp.'],
          decimals: 2,
          showUnit: true,
          barColor: '#3b82f6',
        },
      });
    },
    addEventSummary() {
      const pos = this.findFreeSpot();
      this.elements.push({
        id: crypto.randomUUID(),
        type: 'event-summary',
        x: pos.x,
        y: pos.y,
        width: 400,
        height: 250,
        config: {
          colors: {
            'Critical High': '#ef4444',
            'Critical Low': '#3b82f6',
            Normal: '#22c55e',
            Anomaly: '#a855f7',
          },
        },
      });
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
.header-btn {
  border-radius: 5px !important;
  padding: clamp(1.2rem, 2vw, 1.4rem) clamp(0.8rem, 2vw, 1rem) !important;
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
.header-btn span {
  font-size: 1rem;
  font-weight: 600;
}

.modal-content-wrapper {
  display: flex;
  flex-direction: column;
  margin: 0.5rem;
}

.mobile-picker-block {
  display: flex;
  flex-wrap: wrap;
  justify-content: first baseline;
  gap: 0.5rem;
}

.main-contain {
  display: flex;
  flex-direction: column;
}

.report-meta {
  display: flex;
  width: 100%;
  min-height: 50px;
  padding: 0.5rem;
  background-color: white;
  border: 1px solid var(--quinary-color);
  border-radius: 5px;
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

/* 70/30 layout */
.editor-container {
  display: flex;
  width: 100%;
  height: calc(100vh - 250px);
  margin-top: 1rem;
  overflow: hidden;
  border: 1px solid var(--quinary-color);
  border-radius: 5px;
}
.editor-container.full-width-mode {
  display: flex;
  width: 100%;
  height: calc(100vh - 250px);
}
.editor-container.full-width-mode .element-sidebar {
  display: none !important;
}
.editor-container.edit-mode .canvas-section {
  width: 70%;
}
.editor-container.edit-mode .element-sidebar {
  width: 30%;
  display: block;
}

/* LEFT 70% */
.canvas-section {
  width: 70%;
  background: #f3f5f7;
  display: flex;
  justify-content: center;
  overflow-y: auto;
  box-sizing: border-box;
}
.canvas-section.full {
  width: 100% !important;
}

.canvas-wrapper {
  display: flex;
  justify-content: center;
  align-items: flex-start;
  padding-top: 2rem;
  min-height: calc(1123px + 4rem);
}

.page-a4 {
  width: 794px;
  height: 1123px;
  background: white;
  border: 1px solid #d0d0d0;
  position: relative;

  margin-left: auto;
  margin-right: auto;

  background-image:
    linear-gradient(to right, #f3f3f3 1px, transparent 1px),
    linear-gradient(to bottom, #f3f3f3 1px, transparent 1px);
  background-size: 15px 15px;
}

/* Alignment guides */
.align-guide {
  position: absolute;
  background: rgba(239, 68, 68, 0.9);
  z-index: 5;
}
.align-guide.vertical {
  top: 0;
  bottom: 0;
  width: 1px;
  left: 50%;
}
.align-guide.horizontal {
  left: 0;
  right: 0;
  height: 1px;
  top: 50%;
}

/* RIGHT 30% */
.element-sidebar {
  width: 30%;
  background: white;
  border-left: 1px solid var(--quinary-color);
  padding: 1rem;
  overflow-y: auto;
}

.element-sidebar h3 {
  margin-bottom: 1rem;
}

.element-item {
  padding: 0.75rem;
  border: 1px solid var(--quinary-color);
  border-radius: 5px;
  margin-bottom: 0.5rem;
  cursor: pointer;
  background: #fafafa;
}
.element-item:hover {
  background: #f0f0f0;
}

.mobile-zoom {
  transform: scale(var(--mobile-scale));
  transform-origin: top center !important;
  margin: 0 auto;
}

@media (max-width: 768px) {
  .header {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.6rem;
  }

  .header > div {
    display: flex;
    flex-wrap: wrap;
    justify-content: flex-end;
    width: 100%;
  }

  .report-meta {
    margin-top: 0.25rem;
  }

  :deep(.editor-container) {
    display: block !important;
    width: 100% !important;
    height: auto !important;
    overflow: visible !important;
  }

  :deep(.canvas-section) {
    width: 100% !important;
    max-width: 100% !important;
    padding: 0 !important;
    margin: 0 !important;
    display: block !important;
    text-align: center !important;
    overflow-x: hidden !important;
    overflow-y: hidden !important;
  }

  :deep(.canvas-wrapper) {
    display: flex !important; /* เปลี่ยนจาก block เป็น flex */
    justify-content: center !important; /* สั่งให้ content อยู่ตรงกลาง */
    align-items: flex-start !important;
    width: 100% !important;
    padding-top: 16px !important; /* เว้นระยะบนหน่อย */
    overflow: hidden !important; /* ซ่อนส่วนเกินที่ล้นจอ */
  }

  /* แก้ไขส่วน page-a4 */
  :deep(.page-a4) {
    /* ไม่ต้องกำหนด margin auto ที่นี่ เพราะ flex parent จัดการให้แล้ว */
    width: 794px !important;
    height: 1123px !important;
    flex-shrink: 0 !important; /* สำคัญ! ห้าม flex บีบขนาด A4 */
    transform-origin: top center !important; /* จุดหมุนอยู่ที่กึ่งกลางบน ถูกแล้ว */
  }

  :deep(.mobile-zoom) {
    transform-origin: top center !important;
    margin: 0 auto !important;
  }
}
</style>
