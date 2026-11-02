/* Test-only filesystem fault for the real creat-book child. Never linked into product artifacts. */
#define _GNU_SOURCE
#include <dlfcn.h>
#include <errno.h>
#include <fcntl.h>
#include <limits.h>
#include <stdarg.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/stat.h>
#include <unistd.h>

static int inject(const char *path, int flags) {
    const char *root=getenv("ULIST_BOOK_FAULT_ROOT"), *target=getenv("ULIST_BOOK_FAULT_FILE");
    const char *first=getenv("ULIST_BOOK_FIRST_FILE"), *marker=getenv("ULIST_BOOK_FAULT_MARKER");
    if (!root || !target || !first || !marker || (flags&O_ACCMODE)==O_RDONLY) return 0;
    size_t n=strlen(root);
    if (strncmp(path,root,n) || path[n]!='/' || !strstr(path+n,"/.ulist-book-")) return 0;
    const char *name=strrchr(path,'/');
    if (!name || strcmp(name+1,target)) return 0;
    char previous[PATH_MAX];
    int length=snprintf(previous,sizeof previous,"%.*s/%s",(int)(name-path),path,first);
    struct stat status;
    int ready=length>0 && (size_t)length<sizeof previous && !stat(previous,&status) && status.st_size>0;
    int (*actual)(const char *,int,...)=dlsym(RTLD_NEXT,"open");
    int fd=actual(marker,O_WRONLY|O_CREAT|O_EXCL,0600);
    if(fd>=0) {
        const char *message=ready?"first_docx_present\n":"first_docx_missing\n";
        (void)write(fd,message,strlen(message));(void)close(fd);
    }
    errno=EIO;return 1;
}

#define MODE_ARGUMENT(flags,mode) do { \
    if ((flags&O_CREAT) || ((flags&O_TMPFILE)==O_TMPFILE)) { \
        va_list args;va_start(args,flags);mode=va_arg(args,int);va_end(args); \
    } \
} while(0)

#define WRAP_OPEN(symbol) \
int symbol(const char *path,int flags,...) { \
    int mode=0;MODE_ARGUMENT(flags,mode); \
    if(inject(path,flags))return -1; \
    int (*actual)(const char *,int,...)=dlsym(RTLD_NEXT,#symbol); \
    return actual(path,flags,mode); \
}

#define WRAP_OPENAT(symbol) \
int symbol(int directory,const char *path,int flags,...) { \
    int mode=0;MODE_ARGUMENT(flags,mode); \
    if(inject(path,flags))return -1; \
    int (*actual)(int,const char *,int,...)=dlsym(RTLD_NEXT,#symbol); \
    return actual(directory,path,flags,mode); \
}

WRAP_OPEN(open)
WRAP_OPEN(open64)
WRAP_OPENAT(openat)
WRAP_OPENAT(openat64)
