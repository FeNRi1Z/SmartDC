import { defineStore } from 'pinia';
import api from '../api/axios';

import { ElMessage } from 'element-plus';

export const useSensorStore = defineStore('sensor', {
  state: () => ({
    events: [],
    loadingEvents: false,
    errorEvents: null,
    eventFilter: {
      active: false,
      searchKeyword: '',
      eventType: [],
      equipmentType: [],
      sensorType: [],
      room: [],
      floor: [],
      dateTimeRange: null,
    },
    realtimeQueue: [],
    realtimeConnected: false,
    notifications: [],

    equipments: [],
    loadingEquipments: false,
    errorEquipments: null,
    equipmentFilter: {
      active: false,
      searchKeyword: '',
      equipmentType: [],
      room: [],
      floor: [],
      status: [],
    },

    equipmentById: {},
    loadingEquipment: false,
    errorEquipment: null,

    rooms: [],
    equipmentTypes: [],
    sensorTypes: [],
  }),
  getters: {
    filteredEventData(state) {
      const list = Array.isArray(state.events) ? [...state.events] : [];
      const f = state.eventFilter;

      if (list.length === 0) return [];

      // Search text
      if (f.searchKeyword?.trim()) {
        const kw = f.searchKeyword.toLowerCase();
        list.splice(
          0,
          list.length,
          ...list.filter((row) =>
            Object.values(row).some((v) =>
              String(v).toLowerCase().includes(kw),
            ),
          ),
        );
      }

      if (f.eventType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.eventType.includes(r.eventType)),
        );
      }

      if (f.equipmentType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.equipmentType.includes(r.equipmentType)),
        );
      }

      if (f.sensorType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.sensorType.includes(r.sensorType)),
        );
      }

      if (f.room?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.room.includes(r.room)),
        );
      }

      if (f.floor?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.floor.includes(r.floor)),
        );
      }

      if (f.dateTimeRange?.length === 2) {
        const [start, end] = f.dateTimeRange.map((d) => new Date(d).getTime());
        list.splice(
          0,
          list.length,
          ...list.filter((r) => {
            const t = new Date(r.timestamp).getTime();
            return t >= start && t <= end;
          }),
        );
      }

      return list;
    },
    filteredEquipmentData(state) {
      const list = Array.isArray(state.equipments) ? [...state.equipments] : [];
      const f = state.equipmentFilter;

      if (list.length === 0) return [];

      if (f.searchKeyword?.trim()) {
        const kw = f.searchKeyword.toLowerCase();
        list.splice(
          0,
          list.length,
          ...list.filter((row) =>
            Object.values(row).some((v) =>
              String(v).toLowerCase().includes(kw),
            ),
          ),
        );
      }

      if (f.equipmentType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.equipmentType.includes(r.equipment_type)),
        );
      }

      if (f.room?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.room.includes(r.room)),
        );
      }

      if (f.floor?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.floor.includes(r.floor)),
        );
      }

      if (f.status?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.status.includes(r.status)),
        );
      }

      return list;
    },
    roomOptions(state) {
      if (!Array.isArray(state.rooms) || state.rooms.length === 0) return [];
      return state.rooms.map((item) => ({
        id: item.id,
        room_name: item.name,
        floor: item.more_data,
      }));
    },
    floorOptions(state) {
      if (!Array.isArray(state.rooms) || state.rooms.length === 0) return [];
      const floors = state.rooms.map((r) => r.more_data).filter((f) => !!f);
      return [...new Set(floors)];
    },
    equipmentTypeOptions(state) {
      if (
        !Array.isArray(state.equipmentTypes) ||
        state.equipmentTypes.length === 0
      )
        return [];
      return state.equipmentTypes.map((item) => ({
        id: item.id,
        type_name: item.name,
      }));
    },
    sensorTypeOptions(state) {
      if (!Array.isArray(state.sensorTypes) || state.sensorTypes.length === 0)
        return [];
      return state.sensorTypes.map((item) => ({
        id: item.id,
        type_name: item.name,
        data_unit: item.more_data,
      }));
    },
  },
  actions: {
    async fetchRooms(force = false) {
      if (this.rooms.length > 0 && !force) return;
      try {
        const res = await api.get('/api/rooms');
        this.rooms = res.data.data || [];
      } catch (err) {
        console.error('Failed to fetch rooms:', err);
      }
    },
    async fetchEquipmentTypes(force = false) {
      if (this.equipmentTypes.length > 0 && !force) return;
      try {
        const res = await api.get('/api/equipment-types');
        this.equipmentTypes = res.data.data || [];
      } catch (err) {
        console.error('Failed to fetch equipment types:', err);
      }
    },
    async fetchEvents() {
      this.loadingEvents = true;
      this.errorEvents = null;
      try {
        const res = await api.get('/api/sensors/events');
        this.events = res.data?.data ?? res.data ?? [];
      } catch (error) {
        console.error('Failed to fetch events:', error);
        this.events = []; // fallback safety
        this.errorEvents =
          error.response?.data?.message || error.message || 'Unknown error';
      } finally {
        this.loadingEvents = false;
      }
    },
    // markRealtimeConnected() {
    //   this.realtimeConnected = true;
    // },
    addRealtimeEvent(event) {
      // ใส่บนสุด
      setTimeout(() => {
        this.events.unshift(event);
      }, 2000);

      // ใส่เข้า queue เพื่อใช้ animate หน้า UI
      this.realtimeQueue.unshift(event.id);

      // ล้าง highlight หลัง 3 วิ
      setTimeout(() => {
        const idx = this.realtimeQueue.indexOf(event.id);
        if (idx !== -1) this.realtimeQueue.splice(idx, 1);
      }, 8000);
    },
    updateSuggestionRealtime(payload) {
      const idx = this.events.findIndex((e) => e.id === payload.id);
      if (idx !== -1) {
        this.events[idx].suggestion = payload.suggestion;
        this.events[idx].parsedSuggestion = JSON.parse(payload.suggestion);
      }
    },
    addNotification(event) {
      this.notifications.unshift(event);

      if (this.notifications.length > 5) {
        this.notifications.pop();
      }
    },
    addRealtimeNoti(event) {
      // ใส่บนสุด
      setTimeout(() => {
        this.addNotification(event);
      }, 2000);
    },
    async fetchEquipments() {
      this.loadingEquipments = true;
      this.errorEquipments = null;
      try {
        const res = await api.get('/api/equipments');
        this.equipments = res.data?.data ?? res.data ?? [];
      } catch (error) {
        console.error('Failed to fetch equipments:', error);
        this.equipments = []; // fallback safety
        this.errorEquipments =
          error.response?.data?.message || error.message || 'Unknown error';
      } finally {
        this.loadingEquipments = false;
      }
    },
    async fetchEquipmentById(equipmentId) {
      this.loadingEquipment = true;
      this.errorEquipment = null;
      try {
        const res = await api.get(`/api/equipments/${equipmentId}`);
        this.equipmentById = res.data?.data ?? res.data ?? {};
      } catch (error) {
        console.error('Failed to fetch equipment by ID:', error);
        this.equipmentById = null; // fallback safety
        this.errorEquipment =
          error.response?.data?.message || error.message || 'Unknown error';
      }
    },
    async fetchSensorTypes(force = false) {
      if (this.sensorTypes.length > 0 && !force) return;
      try {
        const res = await api.get('/api/sensor-types');
        this.sensorTypes = res.data.data || [];
      } catch (err) {
        console.error('Failed to fetch sensor types:', err);
      }
    },
    async addNewEquipment(equipmentData) {
      try {
        await api.post('/api/equipments', equipmentData);
        ElMessage({
          message: 'Add new equipment successfully.',
          type: 'success',
          duration: 2000,
        });
      } catch (error) {
        console.error('Failed to add new equipment:', error);
        ElMessage({
          message: 'Failed to add new equipment.',
          type: 'error',
          duration: 3000,
        });
      } finally {
        await this.fetchEquipments();
      }
    },
    async updateEquipment(equipmentId, equipmentData) {
      try {
        await api.patch(`/api/equipments/${equipmentId}`, equipmentData);
        ElMessage({
          message: 'Update equipment successfully.',
          type: 'success',
          duration: 2000,
        });
      } catch (error) {
        console.error('Failed to update equipment:', error);
        ElMessage({
          message: 'Failed to update equipment.',
          type: 'error',
          duration: 3000,
        });
      } finally {
        await this.fetchEquipmentById(equipmentId);
      }
    },
    async deleteEquipment(equipmentId) {
      try {
        await api.delete(`/api/equipments/${equipmentId}`);
        ElMessage({
          message: 'Delete equipment successfully.',
          type: 'success',
          duration: 2000,
        });
        return true;
      } catch (error) {
        console.error('Failed to delete equipment:', error);
        ElMessage({
          message: 'Failed to delete equipment.',
          type: 'error',
          duration: 3000,
        });
        return false;
      }
    },
    async updateSensor(equipmentId, sensorId, sensorData) {
      try {
        await api.patch(`/api/sensors/${sensorId}`, sensorData);
        ElMessage({
          message: 'Update sensor successfully.',
          type: 'success',
          duration: 2000,
        });
      } catch (error) {
        console.error('Failed to update sensor:', error);
        ElMessage({
          message: 'Failed to update sensor.',
          type: 'error',
          duration: 3000,
        });
      } finally {
        await this.fetchEquipmentById(equipmentId);
      }
    },
    async deleteSensor(equipmentId, sensorId) {
      try {
        await api.delete(`/api/sensors/${sensorId}`);
        ElMessage({
          message: 'Delete sensor successfully.',
          type: 'success',
          duration: 2000,
        });
        return true;
      } catch (error) {
        console.error('Failed to delete sensor:', error);
        ElMessage({
          message: 'Failed to delete sensor.',
          type: 'error',
          duration: 3000,
        });
        return false;
      } finally {
        this.fetchEquipmentById(equipmentId);
      }
    },
    async preloadSensorEventData() {
      await Promise.all([
        this.fetchEvents(),
        this.fetchRooms(),
        this.fetchEquipmentTypes(),
        this.fetchSensorTypes(),
      ]);
    },
    async preloadSensorManageData() {
      await Promise.all([
        this.fetchEquipments(),
        this.fetchRooms(),
        this.fetchEquipmentTypes(),
        this.fetchSensorTypes(),
      ]);
    },
    async preloadSensorMonitorData(equipment_id) {
      await Promise.all([
        this.fetchEquipmentById(equipment_id),
        this.fetchRooms(),
      ]);
    },
    async preloadSensorAlertData() {
      await Promise.all([this.fetchSensorTypes()]);
    },
    applyFilters(payload, type) {
      if (type === 'event') {
        console.log('Apply Filter Payload:', payload);
        this.eventFilter = {
          active: false,
          searchKeyword: payload.searchKeywordTemp?.trim() || '',
          eventType: payload.eventTypeTemp || [],
          equipmentType: payload.equipmentTypeTemp || [],
          sensorType: payload.sensorTypeTemp || [],
          room: payload.roomTemp || [],
          floor: payload.floorTemp || [],
          dateTimeRange: payload.dateTimeRangeTemp || null,
        };
        console.log('Apply Filter:', this.eventFilter);
        this.eventFilter.active =
          !!this.eventFilter.searchKeyword ||
          this.eventFilter.eventType.length > 0 ||
          this.eventFilter.equipmentType.length > 0 ||
          this.eventFilter.sensorType.length > 0 ||
          this.eventFilter.room.length > 0 ||
          this.eventFilter.floor.length > 0 ||
          !!this.eventFilter.dateTimeRange;
      }

      if (type === 'equipment') {
        console.log('Apply Filter Payload:', payload);
        this.equipmentFilter = {
          active: false,
          searchKeyword: payload.searchKeywordTemp?.trim() || '',
          equipmentType: payload.equipmentTypeTemp || [],
          room: payload.roomTemp || [],
          floor: payload.floorTemp || [],
          status: payload.statusTemp || [],
        };
        console.log('Apply Filter:', this.equipmentFilter);
        this.equipmentFilter.active =
          !!this.equipmentFilter.searchKeyword ||
          this.equipmentFilter.equipmentType.length > 0 ||
          this.equipmentFilter.room.length > 0 ||
          this.equipmentFilter.floor.length > 0 ||
          this.equipmentFilter.status.length > 0;
      }
    },
    resetFilters(type) {
      if (type === 'event') {
        this.eventFilter = {
          active: false,
          searchKeyword: '',
          eventType: [],
          equipmentType: [],
          sensorType: [],
          room: [],
          floor: [],
          dateTimeRange: null,
        };
      } else if (type === 'equipment') {
        this.equipmentFilter = {
          active: false,
          searchKeyword: '',
          equipmentType: [],
          sensorType: [],
          room: [],
          floor: [],
          status: [],
        };
      }
    },
  },
});
