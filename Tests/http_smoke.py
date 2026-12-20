import urllib.request, urllib.parse, urllib.error, http.cookiejar, sqlite3, base64, uuid, os
from lxml import html
BASE='http://127.0.0.1:5098'
opener=urllib.request.build_opener(urllib.request.ProxyHandler({}), urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()))
PNG=base64.b64decode('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+eW3sAAAAASUVORK5CYII=')
def call(path, data=None, headers=None):
    url=path if path.startswith('http') else BASE+path
    try:
        with opener.open(urllib.request.Request(url,data=data,headers=headers or {}),timeout=15) as response:
            body=response.read()
            return response.status,body,response.url
    except urllib.error.HTTPError as err: 
        return err.code,err.read(),err.url
def get(path):
    status,body,url=call(path)
    assert status==200,(path,status,body[:350])
    return html.fromstring(body)
def form_submit(page, action_contains, fields, files=[]):
    form=page.xpath('//form[contains(@action,$action)]',action=action_contains)[0]
    token=form.xpath('.//input[@name="__RequestVerificationToken"]/@value')[0]
    boundary='----qa'+uuid.uuid4().hex
    parts=[]
    for key,value in [('__RequestVerificationToken',token)]+fields:
        parts.append(f'--{boundary}\r\nContent-Disposition: form-data; name="{key}"\r\n\r\n{value}\r\n'.encode())
    for key,filename,content in files:
        parts.append(f'--{boundary}\r\nContent-Disposition: form-data; name="{key}"; filename="{filename}"\r\nContent-Type: image/png\r\n\r\n'.encode()+content+b'\r\n')
    parts.append(f'--{boundary}--\r\n'.encode())
    status,body,url=call(form.get('action'),b''.join(parts),{'Content-Type':'multipart/form-data; boundary='+boundary})
    assert status==200,(form.get('action'),status,body[:400])
    return html.fromstring(body),url
def text(page): return ' '.join(page.text_content().split())
def success(page): assert page.xpath('//*[contains(@class,"alert-success")]'), text(page)[-1500:]
def by_name(page,name): 
    for tr in page.xpath('//tbody/tr'):
        if name in text(tr): return tr
    raise AssertionError('No row '+name+' in '+text(page)[-700:])
def edit_path(page,name):
    return by_name(page,name).xpath('.//a[@title="Edit"]/@href')[0]
def details_path(page,name): 
    return by_name(page,name).xpath('.//a[contains(@title,"View")]/@href')[0]
def delete(path,name,ok=True):
    page=get(path)
    form=by_name(page,name).xpath('.//form')[0]
    submitted,_=form_submit(page,form.get('action'),[])
    assert submitted.xpath('//*[contains(@class,$klass)]',klass='alert-success' if ok else 'alert-danger'),text(submitted)[-1000:]
    assert (name not in ' '.join(text(r) for r in submitted.xpath('//tbody/tr')))==ok
    return submitted
page=get('/')
assert 'Dashboard overview' in text(page)
print('PASS dashboard')
for kind in ['categories','cinemas','actors']:
    page=get('/Catalog/'+kind+'/create')
    fields=[('Id','0'),('Name','QA '+kind),('Description','Integration test record')]
    files=[]
    if kind=='cinemas': fields.append(('Address','Cairo'))
    if kind!='categories': files=[('Image','test.png',PNG)]
    invalid,_=form_submit(page,'/save',[('Id','0'),('Name','')])
    assert 'required' in text(invalid).lower()
    page,_=form_submit(page,'/save',fields,files)
    success(page)
    item=by_name(page,'QA '+kind)
    if kind!='categories':
        image=item.xpath('.//img/@src')[0]
        assert call(image)[0]==200
    page=get(details_path(page,'QA '+kind))
    assert 'QA '+kind in text(page)
    listing=get('/Catalog/'+kind)
    edit=get(edit_path(listing,'QA '+kind))
    fields=[('Id',edit.xpath('//input[@name="Id"]/@value')[0]),('Name','QA '+kind+' updated'),('Description','Updated demo record')]
    if kind=='cinemas': fields.append(('Address','Giza'))
    page,_=form_submit(edit,'/save',fields)
    success(page)
    by_name(page,'QA '+kind+' updated')
    print('PASS '+kind+' validation, create, details, edit'+(' and image upload' if files else ''))
category_page=get('/Catalog/categories/create')
invalid,_=form_submit(category_page,'/save',[('Id','0'),('Name','QA categories updated')])
assert 'already exists' in text(invalid)
print('PASS duplicate category validation')
page=get('/Movies/Create')
def option(page,id,label): return page.xpath('//select[@id=$id]/option[text()=$label]/@value',id=id,label=label)[0]
category=option(page,'CategoryId','QA categories updated')
cinema=option(page,'CinemaId','QA cinemas updated')
actor=page.xpath('//label[contains(.,"QA actors updated")]/input/@value')[0]
second=page.xpath('//label[contains(.,"Adam Nasser")]/input/@value')[0]
fields=[('Id','0'),('Name','QA Movie'),('Description','A good test movie'),('Price','150'),('Status','NowShowing'),('ShowDateTime','2027-01-01T20:00'),('CategoryId',category),('CinemaId',cinema),('ActorIds',actor),('ActorIds',second)]
invalid,_=form_submit(page,'/Movies/Save',[(k,'-1' if k=='Price' else v) for k,v in fields])
assert invalid.xpath('//*[contains(@class,"field-validation-error") and @data-valmsg-for="Price"]')
print('PASS movie server price validation')
gallery=[('MainImage','poster.png',PNG),('SubImages','gallery1.png',PNG),('SubImages','gallery2.png',PNG)]
page,_=form_submit(get('/Movies/Create'),'/Movies/Save',fields,gallery)
success(page)
by_name(page,'QA Movie')
details=get(details_path(page,'QA Movie'))
assert 'QA actors updated' in text(details) and 'Adam Nasser' in text(details)
assert len(details.xpath('//*[contains(@class,"gallery-existing")]//img'))==2
for path in details.xpath('//img/@src'): assert call(path)[0]==200
edit=get(edit_path(page,'QA Movie'))
movieid=edit.xpath('//input[@name="Id"]/@value')[0]
removeid=edit.xpath('//input[@name="RemoveSubImageIds"]/@value')[0]
fields=[(k,movieid if k=='Id' else '175' if k=='Price' else v) for k,v in fields]+[('RemoveSubImageIds',removeid)]
page,_=form_submit(edit,'/Movies/Save',fields)
success(page)
details=get(details_path(page,'QA Movie'))
assert '175.00' in text(details)
assert len(details.xpath('//*[contains(@class,"gallery-existing")]//img'))==1
print('PASS movie create, edit, details, cast, main and gallery images')
delete('/Catalog/categories','QA categories updated',False)
print('PASS referential integrity')
delete('/Movies','QA Movie')
for kind in ['categories','cinemas','actors']:
    delete('/Catalog/'+kind,'QA '+kind+' updated')
print('PASS delete for all 4 entities')
page=get('/Movies?search=horizon&status=NowShowing')
assert 'Beyond the Horizon' in text(page) and 'The Last Signal' not in text(page)
print('PASS search and filter')
print('ALL HTTP SMOKE CHECKS PASSED')
