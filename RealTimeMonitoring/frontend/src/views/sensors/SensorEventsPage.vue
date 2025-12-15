<template>
  <div class="content-wrapper">
    <div class="header">
      <h2>Sensors Events</h2>
      <div>
        <button
          v-if="eventFilter.active"
          class="reset-btn"
          @click="resetEventFilter"
        >
          Reset
        </button>
        <el-button
          class="header-btn"
          color="var(--primary-color)"
          @click="openFilterModal"
        >
          <div class="header-btn-content">
            <span
              class="material-symbols-rounded"
              :class="{ isFilled: eventFilter.active }"
            >
              filter_alt
            </span>
            <span v-if="!isMobile">Filter</span>
          </div>
        </el-button>
      </div>
    </div>

    <!-- Filter Modal -->
    <BaseModal
      :visible="showFilter"
      title="Events Filter"
      :width="'40%'"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="showFilter = $event"
      @confirm="applyEventFilter"
    >
      <div class="modal-content-wrapper">
        <!-- Date Time Filter -->
        <el-date-picker
          v-if="!isMobile"
          v-model="eventFilterTemp.dateTimeRangeTemp"
          type="datetimerange"
          range-separator="To"
          start-placeholder="Start Date & Time"
          end-placeholder="End Date & Time"
          format="YYYY-MM-DD HH:mm"
          value-format="YYYY-MM-DD HH:mm"
          :shortcuts="dateTimeShortcuts"
          style="width: 100%; margin-bottom: 1rem"
        />

        <div v-else class="mobile-picker-block">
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
              value-format="HH:mm"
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
              value-format="HH:mm"
              :default-value="new Date(2025, 9, 10, 0, 0)"
              size="small"
              style="width: 50%"
            />
          </div>
        </div>
        <!-- Search -->
        <el-input
          v-model="eventFilterTemp.searchKeywordTemp"
          placeholder="Search by keyword..."
          clearable
          style="width: 100%; margin-bottom: 1rem"
        />

        <!-- Event Type Filter -->
        <el-select
          v-model="eventFilterTemp.eventTypeTemp"
          multiple
          clearable
          placeholder="Event Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in eventTypeOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>

        <!-- Equipment Type Filter -->
        <el-select
          v-model="eventFilterTemp.equipmentTypeTemp"
          multiple
          clearable
          placeholder="Equipment Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in equipmentTypeOptions"
            :key="item.id"
            :label="item.type_name"
            :value="item.type_name"
          />
        </el-select>

        <!-- Sensor Type Filter -->
        <el-select
          v-model="eventFilterTemp.sensorTypeTemp"
          multiple
          clearable
          placeholder="Sensor Type"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in sensorTypeOptions"
            :key="item.id"
            :label="item.type_name"
            :value="item.type_name"
          />
        </el-select>

        <!-- Room Filter -->
        <el-select
          v-model="eventFilterTemp.roomTemp"
          multiple
          clearable
          placeholder="Room"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in roomOptions"
            :key="item.id"
            :label="item.room_name"
            :value="item.room_name"
          />
        </el-select>

        <!-- Floor Filter -->
        <el-select
          v-model="eventFilterTemp.floorTemp"
          multiple
          clearable
          placeholder="Floor"
          style="width: 100%; margin-bottom: 1rem"
        >
          <el-option
            v-for="item in floorOptions"
            :key="item"
            :label="item"
            :value="item"
          />
        </el-select>
      </div>

      <template #footer>
        <el-button text @click="showFilter = false">Close</el-button>
        <el-button color="var(--primary-color)" @click="applyEventFilter"
          >Apply</el-button
        >
      </template>
    </BaseModal>

    <!-- Anomaly Modal -->
    <BaseModal
      :visible="showAnomalyModal"
      title="Anomaly Event"
      :width="'60%'"
      :fullscreen="isMobile"
      :align-center="true"
      :show-close="true"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @close="() => (showAnomalyModal = false)"
    >
      <div class="anomaly-modal-wrapper">
        <!-- Event summary card -->
        <div class="event-detail">
          <!-- Header tags -->
          <div class="event-tags-row">
            <el-tag
              :type="getEventTagType(selectedEvent?.eventType)"
              class="event-tag"
            >
              {{ selectedEvent?.eventType }}
            </el-tag>

            <el-tag color="#65737e" class="non-event-tag">
              {{ selectedEvent?.equipmentType }}
            </el-tag>

            <el-tag
              :color="getSensorTagColor(selectedEvent?.sensorType)"
              style="color: white; border-color: transparent"
              class="non-event-tag"
            >
              {{ selectedEvent?.sensorType }}
            </el-tag>
          </div>

          <!-- Meta info grid -->
          <div class="event-meta-grid">
            <div><b>Room:</b> {{ selectedEvent?.room }}</div>
            <div><b>Floor:</b> {{ selectedEvent?.floor }}</div>
            <div><b>Equipment:</b> {{ selectedEvent?.equipmentName }}</div>
            <div><b>Sensor:</b> {{ selectedEvent?.sensorName }}</div>
            <div>
              <b>Timestamp:</b> {{ formatDateTime(selectedEvent?.timestamp) }}
            </div>
          </div>
        </div>

        <!-- Chart -->
        <div class="cusum-chart-wrapper">
          <v-chart
            v-if="cusumOption"
            class="cusum-chart"
            :option="cusumOption"
            autoresize
          />
        </div>

        <!-- Suggestion -->
        <div v-if="selectedEvent?.parsedSuggestion" class="suggestion-card">
          <div class="suggestion-header">
            <h4>💡 Suggestion</h4>
            <h3>{{ selectedEvent.parsedSuggestion.title }}</h3>
            <el-tag class="severity-tag">
              {{ selectedEvent.parsedSuggestion.severity }}
            </el-tag>
          </div>

          <p class="suggestion-summary">
            {{ selectedEvent.parsedSuggestion.summary }}
          </p>

          <!-- Causes -->
          <div class="suggestion-section">
            <h4>Possible Causes</h4>
            <ul class="list">
              <li
                v-for="c in selectedEvent.parsedSuggestion.possible_causes"
                :key="c"
              >
                {{ c }}
              </li>
            </ul>
          </div>

          <!-- Impact -->
          <div class="suggestion-section">
            <h4>Impact</h4>
            <p>{{ selectedEvent.parsedSuggestion.impact }}</p>
          </div>

          <!-- Actions Immediate -->
          <div class="suggestion-section">
            <h4>Immediate Actions</h4>
            <ul class="list">
              <li
                v-for="a in selectedEvent.parsedSuggestion.actions_immediate"
                :key="a"
              >
                {{ a }}
              </li>
            </ul>
          </div>

          <!-- Actions Preventive -->
          <div class="suggestion-section">
            <h4>Preventive Actions</h4>
            <ul class="list">
              <li
                v-for="a in selectedEvent.parsedSuggestion.actions_preventive"
                :key="a"
              >
                {{ a }}
              </li>
            </ul>
          </div>

          <!-- Confidence -->
          <div class="suggestion-section">
            <h4>Confidence</h4>
            <p>{{ selectedEvent.parsedSuggestion.confidence }}</p>
          </div>

          <!-- Data Quality -->
          <div class="suggestion-section">
            <h4>Data Quality</h4>
            <p>{{ selectedEvent.parsedSuggestion.data_quality }}</p>
          </div>
        </div>

        <div v-else class="suggestion-card">
          <div class="suggestion-header">
            <h4>💡 Suggestion</h4>
            <h3>{{ selectedEvent.suggestion }}</h3>
          </div>
        </div>
      </div>
    </BaseModal>

    <div class="main-contain">
      <!-- Desktop table -->
      <el-table
        v-if="!isMobile"
        ref="tableRef"
        :data="paginatedData"
        stripe
        highlight-current-row
        :row-class-name="getRowClass"
        @row-click="handleRowClick"
      >
        <el-table-column
          prop="eventType"
          label="Event Type"
          width="130"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag
              :type="getEventTagType(scope.row.eventType)"
              style="width: 5rem"
            >
              {{ scope.row.eventType }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="room"
          label="Room"
          min-width="100"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="floor"
          label="Floor"
          min-width="80"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag type="info" effect="plain" round style="width: 2rem">
              {{ scope.row.floor }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="equipmentName"
          label="Eqpt. Name"
          min-width="150"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="equipmentType"
          label="Eqpt. Type"
          min-width="100"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag
              color="#65737e"
              style="width: 5rem; border-color: transparent; color: white"
            >
              {{ scope.row.equipmentType }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          prop="sensorName"
          label="Sensor Name"
          min-width="150"
          show-overflow-tooltip
          sortable
        />
        <el-table-column
          prop="sensorType"
          label="Sensor Type"
          min-width="100"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            <el-tag
              :color="getSensorTagColor(scope.row.sensorType)"
              style="width: 5rem; color: white; border-color: transparent"
            >
              {{ scope.row.sensorType }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column
          label="Suggestion"
          min-width="250"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            {{ formatSuggestionCell(scope.row.suggestion) }}
          </template>
        </el-table-column>
        <el-table-column
          prop="timestamp"
          label="Timestamp"
          width="200"
          show-overflow-tooltip
          sortable
        >
          <template #default="scope">
            {{ formatDateTime(scope.row.timestamp) }}
          </template>
        </el-table-column>
      </el-table>

      <!-- Mobile Card -->
      <GridLayout
        v-if="isMobile"
        v-model:layout="layout"
        :is-draggable="false"
        :is-resizable="false"
        :vertical-compact="true"
        :use-css-transforms="true"
        :row-height="20"
        responsive
      >
        <template #item="{ item }">
          <div
            class="event-card"
            :class="{ flash: realtimeQueue.includes(item.data.id) }"
            @click="handleRowClick(item.data)"
          >
            <div>
              <el-tag
                :type="getEventTagType(item.data.eventType)"
                style="width: 25%"
              >
                {{ item.data.eventType }}
              </el-tag>
              <span>{{ item.data.timestamp }}</span>
            </div>

            <div>
              <el-tag color="#65737e" style="width: 25%; color: white">
                {{ item.data.equipmentType }}
              </el-tag>
              <span>{{ item.data.equipmentName }}</span>
            </div>

            <div>
              <el-tag
                :color="getSensorTagColor(item.data.sensorType)"
                style="width: 25%; color: white; border-color: transparent"
              >
                {{ item.data.sensorType }}
              </el-tag>
              <span>{{ item.data.sensorName }}</span>
            </div>

            <div v-if="item.data.suggestion" class="suggestion-box">
              <p>💡 {{ formatSuggestionCell(item.data.suggestion) }}</p>
              <span> more... </span>
            </div>

            <div class="room">
              <el-tag type="info" effect="plain" round>
                {{ item.data.floor }}
              </el-tag>
              <span>{{ item.data.room }}</span>
            </div>
          </div>
        </template>
      </GridLayout>

      <BasePagination
        v-model="currentPage"
        :page-size="pageSize"
        :total="totalItems"
      />
    </div>
  </div>
</template>

<script>
import { formatDateTime } from '../../utils/dateFormat';
import api from '../../api/axios';
import { getSensorConnection } from '../../services/signalr';
import { mapState } from 'pinia';
import { useUiStore } from '../../store/ui';
import { useSensorStore } from '../../store/sensor';

import VChart from 'vue-echarts';
import { GridLayout } from 'grid-layout-plus';

import BaseModal from '../../components/molecules/BaseModal.vue';
import BasePagination from '../../components/molecules/BasePagination.vue';

import {
  ElTable,
  ElTableColumn,
  ElTag,
  ElButton,
  ElSelect,
  ElOption,
  ElInput,
  ElDatePicker,
  ElTimePicker,
} from 'element-plus';
import { mapActions } from 'pinia';
import { mapWritableState } from 'pinia';

export default {
  name: 'SensorEventsPage',
  components: {
    ElTable,
    ElTableColumn,
    ElTag,
    ElButton,
    ElSelect,
    ElOption,
    ElInput,
    ElDatePicker,
    ElTimePicker,
    BaseModal,
    BasePagination,
    GridLayout,
    VChart,
  },
  data() {
    return {
      currentPage: 1,
      pageSize: 17,
      showFilter: false,
      eventFilterTemp: {
        searchKeywordTemp: '',
        eventTypeTemp: [],
        equipmentTypeTemp: [],
        sensorTypeTemp: [],
        roomTemp: [],
        floorTemp: [],
        dateTimeRangeTemp: null,
      },
      layout: [],
      eventTypeOptions: [
        'Anomaly',
        'Critical High',
        'Critical Low',
        'Lost',
        'Normal',
      ],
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
      mobileDateTime: {
        startDate: null,
        startTime: null,
        endDate: null,
        endTime: null,
      },
      currentRowId: null,
      showAnomalyModal: false,
      selectedEvent: null,
      cusumSeries: [],
      cusumOption: null,
    };
  },
  computed: {
    ...mapState(useUiStore, ['isMobile']),
    ...mapState(useSensorStore, [
      'filteredEventData',
      'eventFilter',
      'roomOptions',
      'floorOptions',
      'equipmentTypeOptions',
      'sensorTypeOptions',
    ]),
    ...mapWritableState(useSensorStore, ['realtimeQueue']),
    totalItems() {
      return this.filteredEventData.length;
    },
    paginatedData() {
      const start = (this.currentPage - 1) * this.pageSize;
      const end = this.currentPage * this.pageSize;
      return this.filteredEventData.slice(start, end);
    },
  },
  watch: {
    filteredEventData() {
      this.currentPage = 1;
    },
    paginatedData: {
      immediate: true,
      flush: 'post',
      handler(newData) {
        let y = 0;
        this.layout = newData.map((row, index) => {
          const h = row.suggestion ? 8 : 6;
          const item = {
            x: 0,
            y,
            w: 4,
            h,
            i: String(index),
            data: row,
          };
          y += h;
          return item;
        });
      },
    },
    'eventFilterTemp.dateTimeRangeTemp'(newVal) {
      if (newVal && newVal.length === 2) {
        const [start, end] = newVal;
        const [sDate, sTime] = start.split(' ');
        const [eDate, eTime] = end.split(' ');

        if (this.mobileDateTime.startDate !== sDate)
          this.mobileDateTime.startDate = sDate;
        if (this.mobileDateTime.startTime !== sTime)
          this.mobileDateTime.startTime = sTime;
        if (this.mobileDateTime.endDate !== eDate)
          this.mobileDateTime.endDate = eDate;
        if (this.mobileDateTime.endTime !== eTime)
          this.mobileDateTime.endTime = eTime;
      } else {
        if (this.mobileDateTime.startDate) this.mobileDateTime.startDate = null;
        if (this.mobileDateTime.startTime) this.mobileDateTime.startTime = null;
        if (this.mobileDateTime.endDate) this.mobileDateTime.endDate = null;
        if (this.mobileDateTime.endTime) this.mobileDateTime.endTime = null;
      }
    },
    mobileDateTime: {
      deep: true,
      handler(newVal) {
        const { startDate, startTime, endDate, endTime } = newVal;

        if (startDate && startTime && endDate && endTime) {
          const newRange = [
            `${startDate} ${startTime}`,
            `${endDate} ${endTime}`,
          ];
          const current = this.eventFilterTemp.dateTimeRangeTemp;

          if (
            !current ||
            current[0] !== newRange[0] ||
            current[1] !== newRange[1]
          ) {
            this.eventFilterTemp.dateTimeRangeTemp = newRange;
          }
        } else {
          if (this.eventFilterTemp.dateTimeRangeTemp !== null) {
            this.eventFilterTemp.dateTimeRangeTemp = null;
          }
        }
      },
    },
  },
  async mounted() {
    this.preloadSensorEventData();
    this.resetFilters('event');

    const conn = getSensorConnection();

    conn.off('event-created');
    conn.off('event-updated');

    // New event
    conn.on('event-created', (dto) => {
      this.addRealtimeEvent(dto);
    });

    // suggestion update
    conn.on('event-updated', (payload) => {
      this.updateSuggestionRealtime(payload);

      if (this.selectedEvent?.id === payload.id) {
        this.selectedEvent.parsedSuggestion = JSON.parse(payload.suggestion);
      }

      if (!this.realtimeQueue.includes(payload.id)) {
        this.realtimeQueue.push(payload.id);
      }

      setTimeout(() => {
        const idx = this.realtimeQueue.indexOf(payload.id);
        if (idx !== -1) this.realtimeQueue.splice(idx, 1);
      }, 2000);
    });

    // await startConnection();
    // this.markRealtimeConnected();
  },
  beforeUnmount() {
    const conn = getSensorConnection();

    conn.off('event-created');
    conn.off('event-updated');
  },
  methods: {
    ...mapActions(useSensorStore, [
      'preloadSensorEventData',
      'parseSuggestion',
      'applyFilters',
      'resetFilters',
      // 'markRealtimeConnected',
      'addRealtimeEvent',
      'updateSuggestionRealtime',
    ]),
    formatDateTime,
    openFilterModal() {
      this.eventFilterTemp.searchKeywordTemp = this.eventFilter.searchKeyword;
      this.eventFilterTemp.eventTypeTemp = [...this.eventFilter.eventType];
      this.eventFilterTemp.equipmentTypeTemp = [
        ...this.eventFilter.equipmentType,
      ];
      this.eventFilterTemp.sensorTypeTemp = [...this.eventFilter.sensorType];
      this.eventFilterTemp.roomTemp = [...this.eventFilter.room];
      this.eventFilterTemp.floorTemp = [...this.eventFilter.floor];
      this.eventFilterTemp.dateTimeRangeTemp = this.eventFilter.dateTimeRange
        ? [...this.eventFilter.dateTimeRange]
        : null;

      this.showFilter = true;
    },
    applyEventFilter() {
      this.applyFilters(this.eventFilterTemp, 'event');

      this.showFilter = false;
    },
    resetEventFilter() {
      this.resetFilters('event');

      this.eventFilterTemp.searchKeywordTemp = '';
      this.eventFilterTemp.eventTypeTemp = [];
      this.eventFilterTemp.equipmentTypeTemp = [];
      this.eventFilterTemp.sensorTypeTemp = [];
      this.eventFilterTemp.roomTemp = [];
      this.eventFilterTemp.floorTemp = [];
      this.eventFilterTemp.dateTimeRangeTemp = null;

      if (!this.isMobile) this.$refs.tableRef.clearFilter();
    },
    getEventTagType(eventType) {
      switch (eventType) {
        case 'Critical High':
        case 'Critical Low':
          return 'warning';
        case 'Anomaly':
          return 'danger';
        case 'Lost':
          return 'info';
        default:
          return 'primary';
      }
    },
    getEquipmentTagColor(equipmentType) {
      switch (equipmentType) {
        case 'Air Cond.':
          return '';
        case 'Electricity':
          return '';
        default:
          return '';
      }
    },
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
    getRowClass({ row }) {
      let cls = '';

      if (row.id === this.currentRowId) {
        cls += ' is-selected';
      }

      if (this.realtimeQueue.includes(row.id)) {
        cls += ' row-flash';
      }

      return cls;
    },
    async handleRowClick(row) {
      this.currentRowId = row.id;

      if (row.eventType === 'Anomaly') {
        this.selectedEvent = {
          ...row,
          parsedSuggestion:
            row.suggestion == 'PENDING...' ? '' : JSON.parse(row.suggestion),
        };
        this.showAnomalyModal = true;

        await this.loadCusumData(row.id);
        this.buildCusumChart();
      }
    },
    formatSuggestionCell(raw) {
      if (!raw) return '';

      // PENDING...
      if (raw === 'PENDING...') return 'PENDING...';

      // ลอง parse JSON
      try {
        const obj = JSON.parse(raw);

        // ต้องมี title
        if (obj.title) {
          return obj.summary
            ? `${obj.title} — ${obj.summary.slice(0, 60)}...`
            : obj.title;
        }

        return 'AI suggestion available';
      } catch (e) {
        // ถ้า parse ไม่ได้ แสดงข้อความปกติn
        console.log("Can't parse suggestion cell", e);
        return raw;
      }
    },
    async loadCusumData(eventId) {
      const res = await api.get(`/api/events/${eventId}/cusum`);

      const data = res.data?.data || res.data;

      this.cusumSeries = Array.isArray(data) ? data : [];
    },
    buildCusumChart() {
      if (!Array.isArray(this.cusumSeries) || this.cusumSeries.length === 0) {
        this.cusumOption = null;
        return;
      }

      const x = this.cusumSeries.map((d) => {
        const dt = new Date(d.timestamp);
        return dt.toLocaleTimeString('en-GB', {
          hour: '2-digit',
          minute: '2-digit',
          second: '2-digit',
          hour12: false,
        });
      });

      const colors = {
        Value: '#5470C6',
        TargetValue: '#91CC75',
        UC: '#2f2f2f',
        LC: '#FF9800',
        CUSUM: '#FF9800',
        UCL: '#DC0000',
        LCL: '#DC0000',
      };

      const f = (v) => Number(v).toFixed(3);
      const cusumMerged = this.cusumSeries.map((d) => {
        // เลือกค่าที่แรงกว่า
        return Math.abs(d.uc) >= Math.abs(d.lc) ? d.uc : -Math.abs(d.lc);
      });

      this.cusumOption = {
        tooltip: {
          trigger: 'axis',
          backgroundColor: '#fff',
          borderColor: '#ddd',
          borderWidth: 1,
          textStyle: { color: '#333', fontSize: 12 },
          formatter: (params) => {
            const i = params[0].dataIndex;
            const row = this.cusumSeries[i];
            const fullTime = new Date(row.timestamp).toLocaleString('en-GB', {
              hour12: false,
            });

            const rowHtml = (name, value) => `
          <div style="color:${colors[name]}; font-weight:500;">
            ${name}: ${f(value)}
          </div>
        `;

            return `
          <div style="font-size:12px">
            <div style="font-weight:600; margin-bottom:4px;">${fullTime}</div>
            ${rowHtml('Value', row.value)}
            ${rowHtml('TargetValue', row.baseline_mean)}
            ${rowHtml('CUSUM', Math.abs(row.uc) >= Math.abs(row.lc) ? row.uc : -Math.abs(row.lc))}
            ${rowHtml('UCL', row.ucl)}
            ${rowHtml('LCL', row.lcl)}
          </div>
        `;
          },
        },
        grid: { left: 20, right: 20, top: 30, bottom: 40 },
        legend: {
          data: ['Value', 'TargetValue', 'CUSUM', 'UCL', 'LCL'],
          top: 0,
          selected: {
            Value: false,
            TargetValue: false,
            CUSUM: true,
            UCL: true,
            LCL: true,
          },
        },
        xAxis: {
          type: 'category',
          data: x,
          axisLabel: {
            interval: 'auto',
          },
          splitLine: {
            show: true,
            lineStyle: { color: '#eee', type: 'dashed' },
          },
        },
        yAxis: {
          type: 'value',

          // ยืดแกน Y ให้กว้างกว่าข้อมูลจริงเล็กน้อย
          min: (v) => {
            const rawMin = Math.min(
              v.min,
              Math.min(...this.cusumSeries.map((d) => d.lcl)),
            );
            return Math.floor(rawMin - Math.abs(rawMin) * 0.2); // padding 20%
          },
          max: (v) => {
            const rawMax = Math.max(
              v.max,
              Math.max(...this.cusumSeries.map((d) => d.ucl)),
            );
            return Math.ceil(rawMax + Math.abs(rawMax) * 0.2); // padding 20%
          },

          // ทำเส้น grid ไม่ถี่จนเกินไป
          splitNumber: 8,

          axisLabel: {
            formatter: (v) => v.toFixed(0), // ไม่มีทศนิยม
          },
          splitLine: {
            lineStyle: { color: '#ddd' },
          },
        },
        series: [
          {
            name: 'Value',
            type: 'line',
            data: this.cusumSeries.map((d) => d.value),
            smooth: true,
            symbolSize: 4,
            lineStyle: { color: colors.Value },
          },
          {
            name: 'TargetValue',
            type: 'line',
            data: this.cusumSeries.map((d) => d.baseline_mean),
            smooth: true,
            symbolSize: 0,
            lineStyle: { type: 'dashed', color: colors.TargetValue },
          },
          // {
          //   name: 'UC',
          //   type: 'line',
          //   data: this.cusumSeries.map((d) => d.uc),
          //   smooth: true,
          //   symbolSize: 4,
          //   lineStyle: { color: colors.UC },
          // },
          // {
          //   name: 'LC',
          //   type: 'line',
          //   data: this.cusumSeries.map((d) => d.lc),
          //   smooth: true,
          //   symbolSize: 4,
          //   lineStyle: { color: colors.LC },
          // },
          {
            name: 'CUSUM',
            type: 'line',
            data: cusumMerged,
            smooth: true,
            symbolSize: 4,
            lineStyle: { color: colors.CUSUM },
            itemStyle: { color: colors.CUSUM },
          },
          {
            name: 'UCL',
            type: 'line',
            data: this.cusumSeries.map((d) => d.ucl),
            symbol: 'none',
            lineStyle: { type: 'dashed', color: colors.UCL },
            itemStyle: { color: colors.UCL },
          },
          {
            name: 'LCL',
            type: 'line',
            data: this.cusumSeries.map((d) => d.lcl),
            symbol: 'none',
            lineStyle: { type: 'dashed', color: colors.LCL },
            itemStyle: { color: colors.LCL },
          },
        ],
      };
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
  margin-bottom: 1rem;
}

:deep(.el-table__body tr:hover > td) {
  background-color: var(--septenary-color) !important;
  cursor: pointer;
}
:deep(.el-table__body tr.is-selected > td) {
  background-color: #e6f0ff !important;
  transition: background-color 0.25s ease;
}

/* ทำให้เนียน + ช้าลง */
:deep(.row-flash > td) {
  animation: flashRow 1.5s ease-in-out;
}

@keyframes flashRow {
  0% {
    background-color: #d6f2ff;
    transform: translateX(10px);
    opacity: 0;
  }
  30% {
    opacity: 1;
  }
  100% {
    background-color: transparent;
    transform: translateX(0);
  }
}

/* Mobile */
.flash {
  animation: flashCard 2.5s ease-out;
}

@keyframes flashCard {
  0% {
    background-color: #d6f2ff;
    transform: translateX(10px) scale(1.02);
    opacity: 0;
  }
  30% {
    opacity: 1;
  }
  100% {
    background-color: white;
    transform: translateX(0) scale(1);
  }
}

.anomaly-modal-wrapper {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

/* tag row */
.event-tags-row {
  display: flex;
  justify-content: flex-end;
  flex-wrap: wrap;
  gap: 0.5rem;
  margin-bottom: 0.6rem;
}

/* tag style */
.event-tag {
  font-size: 0.75rem;
  font-weight: 600;
}

.non-event-tag {
  border-color: transparent;
  color: white;
  font-size: 0.75rem;
  font-weight: 600;
}

/* meta layout */
.event-meta-grid {
  display: flex;
  flex-wrap: wrap;
  justify-content: space-between;
  font-size: clamp(0.5, 1vw, 0.88rem);
  color: #444;
}

/* ------------------------------
   AI Suggestion Section (NEW)
--------------------------------*/
.suggestion-card {
  max-height: 350px;
  overflow-y: auto;
  background: #fffdfa;
  border: 1px solid #f5e6c6;
  border-radius: 5px;
  padding: 1rem 1.2rem;
  margin-top: 0.5rem;

  font-size: 0.92rem;
  line-height: 1.55;
  color: #444;

  display: flex;
  flex-direction: column;
  gap: 0.9rem;
}

/* Header: Title + Severity */
.suggestion-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.suggestion-header h4 {
  font-size: 0.85rem;
  margin: 0;
  color: #8a7b5d;
  text-transform: uppercase;
  letter-spacing: 0.04em;
}

.suggestion-header h3 {
  margin: 0;
  font-size: 1.05rem;
  font-weight: 700;
  color: #2d2d2d;
}

.severity-tag {
  padding: 3px 8px;
  border-radius: 5px;
}

/* Summary paragraph */
.suggestion-summary {
  margin: 0;
  color: #505050;
  font-size: 0.95rem;
}

/* Section group */
.suggestion-section {
  margin-top: 0.5rem;
}

.suggestion-section h4 {
  margin: 0 0 0.25rem 0;
  font-size: 0.85rem;
  font-weight: 700;
  color: #6a5e47;
  text-transform: uppercase;
  letter-spacing: 0.04em;
}

/* nice list */
.list {
  list-style-type: disc;
  padding-left: 1.2rem;
  margin: 0;
}

.list li {
  margin-bottom: 0.25rem;
  color: #444;
}

/* Scrollbar */
.suggestion-card::-webkit-scrollbar {
  width: 7px;
}
.suggestion-card::-webkit-scrollbar-thumb {
  background: #e0ceb0;
  border-radius: 5px;
}
.suggestion-card::-webkit-scrollbar-track {
  background: #faf4e6;
}

.cusum-chart-wrapper {
  padding: 0.5rem;
  background: #ffffff;
  border-radius: 5px;
  border: 1px solid #f0f0f0;
}

.cusum-chart {
  width: 100%;
  height: 350px; /* ทำให้เล็กลง */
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

  :deep(.el-picker-panel) {
    width: 100vw !important;
    left: 0 !important;
    right: 0 !important;
    border-radius: 0 !important;
    max-width: 100% !important;
  }

  :deep(.el-date-range-picker__content) {
    flex-direction: column !important;
    gap: 1rem;
  }

  :deep(.el-date-range-picker__time-header) {
    flex-direction: column !important;
    gap: 0.5rem;
  }

  .event-card {
    width: 100%;
    height: 100%;
    background: white;
    border-radius: 5px;
    box-shadow: 0 2px 10px rgba(0, 0, 0, 0.08);
    padding: 0.7rem;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    font-size: 0.9rem;
  }

  .event-card div:nth-child(1) {
    display: flex;
    justify-content: space-between;
  }
  .event-card div:nth-child(2) {
    display: flex;
    gap: 1rem;
  }
  .event-card div:nth-child(3) {
    display: flex;
    gap: 1rem;
  }
  .event-card .room {
    display: flex;
    justify-content: flex-end;
    gap: 0.3rem;
  }

  .suggestion-box {
    font-size: 0.8rem;
    color: black;
    background-color: #fffdfa;
    border: 1px solid #f5e6c6;
    border-radius: 5px;
    padding: 0.2rem 0.5rem;
  }

  .suggestion-box p {
    display: block;
    mask-image: linear-gradient(to bottom, white, transparent);
    height: 3rem;
  }

  .suggestion-box span {
    display: flex;
    justify-self: end;
    font-weight: 500;
  }

  .suggestion-box-modal {
    height: 300px;
    overflow-y: scroll;
  }

  .suggestion-card {
    max-height: 350px;
    padding: 0.9rem 1rem;
    border-radius: 8px;

    background: #fffdfa;
    border: 1px solid #f1e5c3;

    display: flex;
    flex-direction: column;
    gap: 0.8rem;

    font-size: 0.9rem;
    line-height: 1.5;
  }

  /* Header arranged vertically */
  .suggestion-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 0.4rem;
  }

  .suggestion-header h4 {
    font-size: 0.85rem;
    margin: 0;
    color: #8a7b5d;
    text-transform: uppercase;
    letter-spacing: 0.04em;
  }

  .suggestion-header h3 {
    font-size: 1rem;
    margin: 0;
    color: #2d2d2d;
    font-weight: 700;
    line-height: 1.3;
  }

  .severity-tag {
    margin-top: 0.2rem;
    align-self: flex-start;
    font-size: 0.75rem;
    padding: 2px 6px;
  }

  /* summary */
  .suggestion-summary {
    font-size: 0.9rem;
    line-height: 1.45;
    color: #4e4e4e;
  }

  /* section spacing */
  .suggestion-section {
    margin-top: 0.4rem;
  }

  .suggestion-section h4 {
    font-size: 0.8rem;
    color: #6a5e47;
  }

  /* lists compact */
  .list {
    padding-left: 1rem;
  }

  .list li {
    margin-bottom: 0.3rem;
    font-size: 0.88rem;
  }

  /* Small scrollbar */
  .suggestion-card::-webkit-scrollbar {
    width: 4px;
  }
  .suggestion-card::-webkit-scrollbar-thumb {
    background: #e6d4b1;
    border-radius: 5px;
  }

  .cusum-chart {
    height: 350px;
  }
}
</style>
