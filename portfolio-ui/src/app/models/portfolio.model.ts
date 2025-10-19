export interface Education {
  institution: string;
  degree: string;
  location: string;
  duration: string;
  cgpa: string;
}

export interface Experience {
  company: string;
  role: string;
  location: string;
  duration: string;
  responsibilities: string[];
}

export interface Project {
  name: string;
  description: string;
  technologies: string[];
  highlights: string[];
}

export interface Portfolio {
  id?: string;
  fullName: string;
  email: string;
  phone: string;
  linkedIn: string;
  gitHub: string;
  summary: string;
  education: Education[];
  experience: Experience[];
  projects: Project[];
  skills: string[];
  certifications: string[];
}
