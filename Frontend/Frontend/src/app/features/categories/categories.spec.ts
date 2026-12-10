import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { CategoryService } from '../../core/services/category.service';
import { Categories } from './categories';

describe('Categories', () => {
  let component: Categories;
  let fixture: ComponentFixture<Categories>;
  let categoryService: {
    getAll: ReturnType<typeof vi.fn>;
    getById: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    categoryService = {
      getAll: vi.fn().mockReturnValue(of([
        { categoryId: 1, categoryName: 'Electronics', description: 'Devices', isActive: true }
      ])),
      getById: vi.fn(),
      create: vi.fn().mockReturnValue(of({
        categoryId: 2, categoryName: 'Books', description: null, isActive: true
      })),
      update: vi.fn().mockReturnValue(of(undefined)),
      delete: vi.fn().mockReturnValue(of(undefined))
    };

    await TestBed.configureTestingModule({
      imports: [Categories],
      providers: [{ provide: CategoryService, useValue: categoryService }]
    }).compileComponents();

    fixture = TestBed.createComponent(Categories);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('creates a component and loads categories', () => {
    expect(component).toBeTruthy();
    expect(categoryService.getAll).toHaveBeenCalled();
    expect(component.categories.length).toBe(1);
  });

  it('renders category fields', () => {
    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Electronics');
    expect(text).toContain('Devices');
  });

  it('validates the category name', () => {
    component.categoryForm.controls.categoryName.setValue('');
    component.submit();
    expect(component.categoryForm.invalid).toBe(true);
    expect(categoryService.create).not.toHaveBeenCalled();
  });

  it('rejects a whitespace-only category name', () => {
    component.categoryForm.controls.categoryName.setValue('   ');
    component.submit();
    expect(component.categoryForm.controls.categoryName.hasError('pattern')).toBe(true);
    expect(categoryService.create).not.toHaveBeenCalled();
  });

  it('creates a category and reloads the list', () => {
    component.categoryForm.controls.categoryName.setValue('Books');
    component.categoryForm.controls.description.setValue('Reading');
    component.submit();
    expect(categoryService.create).toHaveBeenCalledWith({
      categoryName: 'Books',
      description: 'Reading'
    });
    expect(categoryService.getAll).toHaveBeenCalledTimes(2);
  });

  it('updates a category and reloads the list', () => {
    component.edit(component.categories[0]);
    component.categoryForm.controls.categoryName.setValue('Electronics Updated');
    component.submit();
    expect(categoryService.update).toHaveBeenCalledWith(1, {
      categoryName: 'Electronics Updated',
      description: 'Devices',
      isActive: true
    });
    expect(categoryService.getAll).toHaveBeenCalledTimes(2);
  });

  it('soft deletes after confirmation and reloads the list', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    component.delete(component.categories[0]);
    expect(categoryService.delete).toHaveBeenCalledWith(1);
    expect(categoryService.getAll).toHaveBeenCalledTimes(2);
  });

  it('shows API errors', () => {
    categoryService.getAll.mockReturnValueOnce(throwError(() => ({
      error: { message: 'API unavailable' }
    })));
    component.loadCategories();
    expect(component.errorMessage).toBe('API unavailable');
  });

  it('shows duplicate-name errors from the API', () => {
    categoryService.create.mockReturnValueOnce(throwError(() => ({
      error: { message: 'Category already exists.' }
    })));
    component.categoryForm.controls.categoryName.setValue('Electronics');
    component.submit();
    expect(component.errorMessage).toBe('Category already exists.');
    expect(component.loading).toBe(false);
  });
});
